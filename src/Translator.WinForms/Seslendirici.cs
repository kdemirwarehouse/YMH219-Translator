using System.Globalization;
using System.Speech.Synthesis;
using Translator.Core.Modeller;

namespace Translator.WinForms;

// Windows'un konuşma motoruyla çeviriyi sesli okur; SpeechSynthesizer'ı sarmalayıp (kapsülleme) formdan gizler.
// IDisposable çünkü sentezleyici işletim sistemi kaynağı tutar.
public class Seslendirici : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();

    // Okuma kendiliğinden ya da Durdur ile bittiğinde tetiklenir (arayüz iş parçacığında olmayabilir).
    public event EventHandler? OkumaBitti;

    public Seslendirici()
    {
        _sentezleyici.SpeakCompleted += (_, _) => OkumaBitti?.Invoke(this, EventArgs.Empty);
    }

    public bool Okuyor => _sentezleyici.State == SynthesizerState.Speaking;

    // Okumayı başlatır (bloklamaz). O dil için kurulu ses varsa true, yoksa varsayılan sesle okuyup false döner.
    public bool OkuAsync(string metin, Dil dil)
    {
        Durdur();

        InstalledVoice? ses = SesBul(dil);
        if (ses != null)
            _sentezleyici.SelectVoice(ses.VoiceInfo.Name);

        _sentezleyici.SpeakAsync(metin);
        return ses != null;
    }

    public void Durdur()
    {
        _sentezleyici.SpeakAsyncCancelAll();
    }

    // Önce kültürü birebir tutan sese bakar (zh-CN), yoksa sadece dil kısmı tutan sese (en-US ~ en-GB).
    private InstalledVoice? SesBul(Dil dil)
    {
        var sesler = _sentezleyici.GetInstalledVoices().Where(v => v.Enabled).ToList();

        string tamKod = dil.Kod;
        string anaKod = new CultureInfo(dil.Kod).TwoLetterISOLanguageName;

        return sesler.FirstOrDefault(v => string.Equals(v.VoiceInfo.Culture.Name, tamKod, StringComparison.OrdinalIgnoreCase))
            ?? sesler.FirstOrDefault(v => v.VoiceInfo.Culture.TwoLetterISOLanguageName == anaKod);
    }

    public void Dispose()
    {
        _sentezleyici.SpeakAsyncCancelAll();
        _sentezleyici.Dispose();
    }
}
