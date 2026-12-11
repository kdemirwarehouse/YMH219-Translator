namespace Translator.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // // Uygulama yapılandırması (DPI, varsayılan yazı tipi) başlatılır.
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm());
    }    
}