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

        // Son çare: arayüzdeki yakalanmamış hatalar uygulamayı kapatmasın, kullanıcıya bildirilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => BeklenmeyenHata(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => BeklenmeyenHata(e.ExceptionObject as Exception);

        // Bağımlılıklar burada kurulup forma verilir.
        var ayarlar = AyarOkuyucu.Oku();
        var servis = CeviriServisiFabrikasi.Kur(ayarlar);
        var gecmis = new GecmisDeposu(GecmisDeposu.VarsayilanYol());
        gecmis.Yukle();

        Application.Run(new AnaForm(servis, gecmis, new Seslendirici(), ayarlar, CeviriServisiFabrikasi.Kur));
    }

    // Hatayı hata.log dosyasına yazar ve kısa bir uyarı gösterir; bu metodun kendisi asla hata fırlatmaz.
    private static void BeklenmeyenHata(Exception? hata)
    {
        try
        {
            string klasor = Path.GetDirectoryName(GecmisDeposu.VarsayilanYol())!;
            Directory.CreateDirectory(klasor);
            File.AppendAllText(Path.Combine(klasor, "hata.log"), DateTime.Now + Environment.NewLine + hata + Environment.NewLine + Environment.NewLine);
        }
        catch
        {
            // Log yazılamıyorsa sessizce geç.
        }

        try
        {
            MessageBox.Show("Beklenmeyen bir hata oluştu. Uygulama çalışmaya devam edecek; sorun sürerse yeniden başlatın.",
                "YMH219 Çeviri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch
        {
        }
    }
}
