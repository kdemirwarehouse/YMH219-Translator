using System.Net.NetworkInformation;
using Translator.Core.Hatalar;
using Translator.Core.Metin;
using System.Text;
using Translator.Core.Gecmis;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.WinForms;

// Ana pencere: sadece arayüzle ilgilenir; çeviri, geçmiş ve ses işleri dışarıdan verilen sınıflarda yapılır.
public partial class AnaForm : Form
{
    private readonly ParcaliCeviriServisi _servis;
    private readonly GecmisDeposu _gecmis;
    private readonly Seslendirici _seslendirici;

    private CancellationTokenSource? _iptalKaynagi;   // çeviri sürerken doludur
    private CeviriSonucu? _sonSonuc;                    // ekrandaki son çeviri
    private bool _kapaniyor;

    // Servisleri form kendisi üretmez; Program.cs oluşturup verir.
    public AnaForm(ParcaliCeviriServisi servis, GecmisDeposu gecmis, Seslendirici seslendirici)
    {
        _servis = servis;
        _gecmis = gecmis;
        _seslendirici = seslendirici;

        InitializeComponent();
        DilleriDoldur();
        OlaylariBagla();
        SayaciGuncelle();
    }

    // Kaynak listesinde "Dili algıla" var, hedef listesinde yok. Varsayılan: Türkçe -> English.
    private void DilleriDoldur()
    {
        cmbKaynak.Items.AddRange(DilListesi.Tumu.ToArray());
        cmbHedef.Items.AddRange(DilListesi.HedefDiller.ToArray());
        cmbKaynak.SelectedItem = DilListesi.KoddanBul("tr");
        cmbHedef.SelectedItem = DilListesi.KoddanBul("en");
    }

    private void OlaylariBagla()
    {
        txtKaynak.TextChanged += (_, _) => SayaciGuncelle();
        btnCevir.Click += async (_, _) => await CevirAsync();
        btnIptal.Click += (_, _) => _iptalKaynagi?.Cancel();
        btnTersle.Click += (_, _) => DilleriTersle();
        btnKopyala.Click += (_, _) => SonucuKopyala();
        btnTemizle.Click += (_, _) => Temizle();
        lstAlternatifler.DoubleClick += (_, _) => AlternatifiSec();
        KeyDown += AnaForm_KeyDown;
        FormClosing += AnaForm_FormClosing;
        btnTekrarDene.Click += async (_, _) => await CevirAsync();
        // Etiketler uzun metinde alt satıra insin diye azami genişlikleri panele göre ayarlanır.
        pnlHata.SizeChanged += (_, _) => lblHata.MaximumSize = new Size(Math.Max(100, pnlHata.Width - btnTekrarDene.Width - 20), 0);
        tlpKaynak.SizeChanged += (_, _) => lblSayac.MaximumSize = new Size(Math.Max(100, tlpKaynak.Width - 12), 0);
        tlpSonuc.SizeChanged += (_, _) => lblBilgi.MaximumSize = new Size(Math.Max(100, tlpSonuc.Width - 12), 0);
        // OLAYLAR-SONU
    }

    // "128 karakter · 140 bayt — ..." : API sınırı bayt cinsinden olduğu için ikisini de göstermek faydalı.
    private void SayaciGuncelle()
    {
        string metin = txtKaynak.Text;
        int bayt = Encoding.UTF8.GetByteCount(metin);
        lblSayac.Text = $"{metin.Length} karakter · {bayt} bayt — uzun metinler parça parça çevrilir";
    }

    // ---------- Çeviri akışı ----------

    // Çeviri butonu / Ctrl+Enter bunu çağırır. Hiçbir exception dışarı çıkmaz, form donmaz (await ile beklenir).
    private async Task CevirAsync()
    {
        if (_iptalKaynagi != null) return;   // zaten bir çeviri sürüyor

        var kaynak = (Dil)cmbKaynak.SelectedItem!;
        var hedef = (Dil)cmbHedef.SelectedItem!;
        string metin = txtKaynak.Text;

        // İstek atmadan önce yerel kontroller.
        if (string.IsNullOrWhiteSpace(metin))
        {
            Durum("Çevrilecek bir metin yazın.", uyari: true);
            return;
        }
        if (kaynak != Dil.Otomatik && kaynak.Kod == hedef.Kod)
        {
            Durum("Kaynak ve hedef dil aynı olamaz.", uyari: true);
            return;
        }
        if (!NetworkInterface.GetIsNetworkAvailable())
        {
            HataGoster("İnternet bağlantısı yok. Bağlantınızı kontrol edip tekrar deneyin.", tekrarDene: true);
            return;
        }

        HataTemizle();

        _iptalKaynagi = new CancellationTokenSource();
        CeviriDurumunuAyarla(suruyor: true, parcaSayisi: MetinBolucu.Bol(metin).Count);
        var ilerleme = new Progress<(int bitti, int toplam)>(IlerlemeGuncelle);

        try
        {
            CeviriSonucu sonuc = await _servis.CevirAsync(metin, kaynak, hedef, ilerleme, _iptalKaynagi.Token);
            if (_kapaniyor) return;
            SonucuGoster(sonuc);
        }
        catch (CeviriHatasi hata) when (hata.Tur == HataTuru.Iptal)
        {
            if (_kapaniyor) return;
            Durum("Çeviri iptal edildi.");   // kullanıcı istedi, hata sayılmaz
        }
        catch (CeviriHatasi hata)
        {
            if (_kapaniyor) return;
            // Geçici sorunlarda "Tekrar dene" sunulur; kota dolmuşsa ya da girdi hatalıysa anlamsız olur.
            bool tekrarDenenebilir = hata.Tur is HataTuru.BaglantiYok or HataTuru.ZamanAsimi
                                     or HataTuru.ServisHatasi or HataTuru.GecersizCevap;
            HataGoster(hata.Message, tekrarDenenebilir);
        }
        catch (Exception)
        {
            // Beklenmeyen hata: ayrıntı kullanıcıya gösterilmez ama uygulama kapanmaz.
            if (_kapaniyor) return;
            HataGoster("Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.", tekrarDene: true);
        }
        finally
        {
            _iptalKaynagi?.Dispose();
            _iptalKaynagi = null;
            if (!_kapaniyor) CeviriDurumunuAyarla(suruyor: false, parcaSayisi: 0);
        }
    }

    // Çeviri sürerken butonları ve ilerleme çubuğunu ayarlar.
    private void CeviriDurumunuAyarla(bool suruyor, int parcaSayisi)
    {
        btnCevir.Enabled = !suruyor;
        btnCevir.Text = suruyor ? "Çevriliyor..." : "Çevir";
        btnIptal.Enabled = suruyor;
        btnTersle.Enabled = !suruyor;
        progressDurum.Visible = suruyor;

        if (!suruyor) return;

        if (parcaSayisi > 1)
        {
            // Parçalı çeviride gerçek ilerleme göster.
            progressDurum.Style = ProgressBarStyle.Blocks;
            progressDurum.Maximum = parcaSayisi;
            progressDurum.Value = 0;
            Durum($"Parça 1/{parcaSayisi} çevriliyor...");
        }
        else
        {
            progressDurum.Style = ProgressBarStyle.Marquee;
            Durum("Çevriliyor...");
        }
    }

    // ParcaliCeviriServisi her parça bitince (biten, toplam) bildirir.
    private void IlerlemeGuncelle((int bitti, int toplam) p)
    {
        if (_kapaniyor || _iptalKaynagi == null || p.toplam < 2) return;

        progressDurum.Maximum = p.toplam;
        progressDurum.Value = Math.Min(p.bitti, p.toplam);
        Durum(p.bitti < p.toplam ? $"Parça {p.bitti + 1}/{p.toplam} çevriliyor..." : "Parçalar birleştiriliyor...");
    }

    // Sonucu, çeviren servisi ve (varsa) algılanan dili gösterir.
    private void SonucuGoster(CeviriSonucu sonuc)
    {
        _sonSonuc = sonuc;
        txtSonuc.Text = sonuc.CevrilmisMetin.ReplaceLineEndings();

        lstAlternatifler.Items.Clear();
        lstAlternatifler.Items.AddRange(sonuc.Alternatifler.ToArray<object>());

        var bilgi = new StringBuilder("Çeviren: " + sonuc.Saglayici);
        if (sonuc.EslesmeOrani is double oran)
            bilgi.Append($" · Eşleşme %{Math.Round(oran * 100)}");
        if (sonuc.AlgilananDil != null)
            bilgi.Append(" · Algılanan dil: " + sonuc.AlgilananDil.Ad);
        if (sonuc.AlgilananDil != null && sonuc.AlgilananDil.Kod == sonuc.HedefDil.Kod)
            bilgi.Append("\r\nMetin zaten hedef dilde görünüyor.");
        lblBilgi.Text = bilgi.ToString();

        Durum("Çeviri tamamlandı.");
    }

    // ---------- Diğer butonlar ----------

    // ⇄: dilleri ve metinleri yer değiştirir.
    private void DilleriTersle()
    {
        var kaynak = (Dil)cmbKaynak.SelectedItem!;
        var hedef = (Dil)cmbHedef.SelectedItem!;
        Dil yeniKaynak = hedef;
        Dil yeniHedef = kaynak;

        if (kaynak == Dil.Otomatik)
        {
            // Kaynak "algıla" ise hedefe son çeviride algılanan dil konur.
            if (_sonSonuc?.AlgilananDil == null)
            {
                Durum("Önce bir çeviri yapın veya kaynak dili seçin.", uyari: true);
                return;
            }
            yeniHedef = _sonSonuc.AlgilananDil;
        }

        cmbKaynak.SelectedItem = yeniKaynak;
        cmbHedef.SelectedItem = yeniHedef;

        (txtKaynak.Text, txtSonuc.Text) = (txtSonuc.Text, txtKaynak.Text);
        SonucuSifirla();
        HataTemizle();
        Durum("Diller yer değiştirdi.");
    }

    private void SonucuKopyala()
    {
        if (string.IsNullOrEmpty(txtSonuc.Text))
        {
            Durum("Kopyalanacak bir çeviri yok.", uyari: true);
            return;
        }
        try
        {
            Clipboard.SetText(txtSonuc.Text);
            Durum("Çeviri panoya kopyalandı.");
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            Durum("Pano şu an kullanılamıyor, tekrar deneyin.", uyari: true);   // başka program panoyu tutuyor olabilir
        }
    }

    private void Temizle()
    {
        txtKaynak.Clear();
        txtSonuc.Clear();
        SonucuSifirla();
        HataTemizle();
        Durum("Hazır");
        txtKaynak.Focus();
    }

    // Sonuca bağlı yan bilgileri (alternatifler, bilgi etiketi, son sonuç) temizler.
    private void SonucuSifirla()
    {
        _sonSonuc = null;
        lstAlternatifler.Items.Clear();
        lblBilgi.Text = "";
    }

    // "Diğer çeviriler" listesinde çift tıklanan öneriyi sonuç alanına alır.
    private void AlternatifiSec()
    {
        if (lstAlternatifler.SelectedItem is string oneri)
        {
            txtSonuc.Text = oneri;
            Durum("Alternatif çeviri sonuca alındı.");
        }
    }

    private void AnaForm_KeyDown(object? sender, KeyEventArgs e)
    {
        // Ctrl+Enter = Çevir (Enter tek başına metin kutusunda yeni satır açar).
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            if (btnCevir.Enabled) btnCevir.PerformClick();
        }
    }

    // Kapanırken süren çeviriyi iptal et, kaynakları bırak.
    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _kapaniyor = true;
        _iptalKaynagi?.Cancel();
        _iptalKaynagi?.Dispose();
        _seslendirici.Dispose();
    }

    // ---------- Hata gösterimi ----------

    // Hata, sonuç alanının üstünde kırmızı şeritte görünür (MessageBox yok); uygunsa "Tekrar dene" düğmesi de çıkar.
    private void HataGoster(string mesaj, bool tekrarDene)
    {
        lblHata.Text = mesaj;
        btnTekrarDene.Visible = tekrarDene;
        pnlHata.Visible = true;
        Durum("Çeviri yapılamadı.", uyari: true);
    }

    private void HataTemizle()
    {
        pnlHata.Visible = false;
        lblHata.Text = "";
    }

    // Durum çubuğuna mesaj yazar; uyarılar turuncu görünür.
    private void Durum(string mesaj, bool uyari = false)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = uyari ? Color.DarkOrange : SystemColors.ControlText;
    }
}
