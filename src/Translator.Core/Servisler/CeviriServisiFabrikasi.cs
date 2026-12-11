using Translator.Core.Ayarlar;

namespace Translator.Core.Servisler;

// Ayarlara bakıp servis zincirini kurar; hangi sınıfın hangisini sardığı tek yerde görünür.
// Zincir: Parçalı( Yedekli( [DeepL (anahtar varsa), LibreTranslate (adres varsa), MyMemory] ) )
public static class CeviriServisiFabrikasi
{
    public static ParcaliCeviriServisi Kur(UygulamaAyarlari ayarlar)
    {
        // Tek paylaşılan HttpClient: her istekte yenisini açmak soket tüketir.
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(ayarlar.ZamanAsimiSaniye) };

        var servisler = new List<ICeviriServisi>();

        // Anahtar yoksa DeepL hiç oluşturulmaz.
        if (!string.IsNullOrWhiteSpace(ayarlar.DeepLAnahtari))
            servisler.Add(new DeepLCeviriServisi(http, ayarlar.DeepLAnahtari));

        // Adres girilmemişse ya da geçersizse LibreTranslate de atlanır (uygulama açılışta hata vermez).
        if (LibreTranslateCeviriServisi.GecerliAdresMi(ayarlar.LibreTranslateAdresi))
            servisler.Add(new LibreTranslateCeviriServisi(http, ayarlar.LibreTranslateAdresi!, ayarlar.LibreTranslateAnahtari));

        // MyMemory anahtarsız olduğu için her zaman son çare olarak zincirde bulunur.
        servisler.Add(new MyMemoryCeviriServisi(http));

        // Parçalama MyMemory'nin 500 bayt sınırı içindir; DeepL'e de parça gitmesi sorun değil.
        return new ParcaliCeviriServisi(new YedekliCeviriServisi(servisler));
    }
}
