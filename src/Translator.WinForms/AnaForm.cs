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
        // OLAYLAR-SONU
    }

    // "128 karakter · 140 bayt — ..." : API sınırı bayt cinsinden olduğu için ikisini de göstermek faydalı.
    private void SayaciGuncelle()
    {
        string metin = txtKaynak.Text;
        int bayt = Encoding.UTF8.GetByteCount(metin);
        lblSayac.Text = $"{metin.Length} karakter · {bayt} bayt — uzun metinler parça parça çevrilir";
    }
}
