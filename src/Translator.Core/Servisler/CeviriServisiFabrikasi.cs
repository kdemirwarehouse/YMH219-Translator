using Translator.Core.Ayarlar;

namespace Translator.Core.Servisler;

// Ayarlara bakıp servis zincirini kurar; hangi sınıfın hangisini sardığı tek yerde görünür.
// Zincir: Parçalı( Yedekli( [DeepL (anahtar varsa), MyMemory] ) )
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

        servisler.Add(new MyMemoryCeviriServisi(http));

        // Parçalama MyMemory'nin 500 bayt sınırı içindir; DeepL'e de parça gitmesi sorun değil.
        return new ParcaliCeviriServisi(new YedekliCeviriServisi(servisler));
    }
}
