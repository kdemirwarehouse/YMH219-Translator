using Translator.Core.Ayarlar;
using Translator.Core.Servisler;

namespace Translator.WinForms;

// Ayarlar penceresi: sadece değerleri alıp doğrular. Dosyaya yazma işini çağıran (AnaForm / AyarOkuyucu) yapar.
public partial class AyarlarFormu : Form
{
    // Tamam'a basılırsa düzenlenmiş ayarlar burada olur.
    public UygulamaAyarlari Sonuc { get; private set; }

    public AyarlarFormu(UygulamaAyarlari mevcut)
    {
        // Pencere kopya üzerinde çalışır; Vazgeç denirse asıl ayarlar bozulmaz.
        Sonuc = mevcut.Kopyala();

        InitializeComponent();

        txtDeepL.Text = mevcut.DeepLAnahtari;
        txtLibreAdres.Text = mevcut.LibreTranslateAdresi;
        txtLibreAnahtar.Text = mevcut.LibreTranslateAnahtari;
        nudZaman.Value = Math.Clamp(mevcut.ZamanAsimiSaniye, (int)nudZaman.Minimum, (int)nudZaman.Maximum);

        chkGoster.CheckedChanged += (_, _) =>
        {
            txtDeepL.UseSystemPasswordChar = !chkGoster.Checked;
            txtLibreAnahtar.UseSystemPasswordChar = !chkGoster.Checked;
        };
        btnKaydet.Click += (_, _) => Kaydet();
    }

    private void Kaydet()
    {
        string adres = txtLibreAdres.Text.Trim();
        if (adres.Length > 0 && !LibreTranslateCeviriServisi.GecerliAdresMi(adres))
        {
            lblHata.Text = "LibreTranslate adresi http:// veya https:// ile başlamalı (örn. http://localhost:5000).";
            txtLibreAdres.Focus();
            return;
        }

        Sonuc.DeepLAnahtari = BosuNullYap(txtDeepL.Text);
        Sonuc.LibreTranslateAdresi = BosuNullYap(adres);
        Sonuc.LibreTranslateAnahtari = BosuNullYap(txtLibreAnahtar.Text);
        Sonuc.ZamanAsimiSaniye = (int)nudZaman.Value;

        DialogResult = DialogResult.OK;
    }

    // Boş girişler dosyada "" yerine null olarak kalsın.
    private static string? BosuNullYap(string metin) => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
