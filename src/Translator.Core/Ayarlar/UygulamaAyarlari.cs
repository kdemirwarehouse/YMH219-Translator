namespace Translator.Core.Ayarlar;

// ayarlar.local.json dosyasındaki ayarları tutan basit veri sınıfı (kapsülleme: ayarlar tek yerde toplanır).
public class UygulamaAyarlari
{
    // DeepL API anahtarı; boşsa DeepL hiç kullanılmaz.
    public string? DeepLAnahtari { get; set; }

    // HTTP isteği zaman aşımı (saniye).
    public int ZamanAsimiSaniye { get; set; } = 15;
}
