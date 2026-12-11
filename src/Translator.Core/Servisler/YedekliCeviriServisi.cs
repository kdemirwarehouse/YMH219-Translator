using Translator.Core.Hatalar;
using Translator.Core.Modeller;

namespace Translator.Core.Servisler;

// Composite fikri: birden çok ICeviriServisi'ni tek bir servis gibi gösterir ve biri başarısız olursa sıradakini dener.
public class YedekliCeviriServisi : ICeviriServisi
{
    private readonly IReadOnlyList<ICeviriServisi> _servisler;

    public string Ad => "Yedekli (" + string.Join(" → ", _servisler.Select(s => s.Ad)) + ")";

    public YedekliCeviriServisi(IReadOnlyList<ICeviriServisi> servisler)
    {
        if (servisler is null || servisler.Count == 0)
            throw new ArgumentException("En az bir çeviri servisi gerekli.", nameof(servisler));
        _servisler = servisler;
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        CeviriHatasi? sonHata = null;

        foreach (ICeviriServisi servis in _servisler)
        {
            try
            {
                // Sonuçtaki Saglayici alanı, çeviriyi yapan servisin adını zaten taşır.
                return await servis.CevirAsync(metin, kaynak, hedef, iptal);
            }
            catch (CeviriHatasi hata)
            {
                // İptal ve internet yokluğunda diğer servisi denemek anlamsız.
                if (hata.Tur is HataTuru.Iptal or HataTuru.BaglantiYok)
                    throw;

                sonHata = hata;   // diğer hatalarda sıradaki servise geç
            }
        }

        throw sonHata!;   // liste boş olamaz, buraya gelindiyse hepsi başarısız olmuştur
    }
}
