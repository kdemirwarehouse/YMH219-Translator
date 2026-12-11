namespace Translator.Core.Ayarlar;

// ayarlar.local.json dosyasındaki ayarları tutan basit veri sınıfı (kapsülleme: ayarlar tek yerde toplanır).
public class UygulamaAyarlari
{
    // DeepL API anahtarı; boşsa DeepL hiç kullanılmaz.
    public string? DeepLAnahtari { get; set; }

    // LibreTranslate sunucusunun adresi (örn. http://localhost:5000); boşsa LibreTranslate kullanılmaz.
    public string? LibreTranslateAdresi { get; set; }

    // LibreTranslate sunucusu anahtar istiyorsa buraya yazılır; istemiyorsa boş kalır.
    public string? LibreTranslateAnahtari { get; set; }

    // HTTP isteği zaman aşımı (saniye).
    public int ZamanAsimiSaniye { get; set; } = 15;

    // Son seçilen diller (dil kodu); uygulama bir sonraki açılışta bunları seçili getirir.
    public string? SonKaynakDil { get; set; }
    public string? SonHedefDil { get; set; }

    // Ayar penceresi asıl ayarları bozmadan, kopya üzerinde çalışsın diye.
    public UygulamaAyarlari Kopyala() => (UygulamaAyarlari)MemberwiseClone();
}
