using Translator.Core.Ayarlar;
using Translator.Core.Gecmis;
using Translator.Core.Servisler;

namespace Translator.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        // Uygulama yapılandırması (DPI, varsayılan yazı tipi) başlatılır.
        ApplicationConfiguration.Initialize();

        // Bağımlılıklar burada kurulup forma verilir.
        var ayarlar = AyarOkuyucu.Oku();
        var servis = CeviriServisiFabrikasi.Kur(ayarlar);
        var gecmis = new GecmisDeposu(GecmisDeposu.VarsayilanYol());
        gecmis.Yukle();

        Application.Run(new AnaForm(servis, gecmis, new Seslendirici()));
    }
}
