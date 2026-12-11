using Translator.Core.Hatalar;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// Testlerde ICeviriServisi yerine kullanılan sahte servis; gelen çağrıları kaydeder.
public class SahteServis : ICeviriServisi
{
    private readonly Func<string, Dil, Dil, CeviriSonucu> _davranis;

    public string Ad { get; }
    public List<(string Metin, Dil Kaynak, Dil Hedef)> Cagrilar { get; } = new();

    public SahteServis(string ad, Func<string, Dil, Dil, CeviriSonucu> davranis)
    {
        Ad = ad;
        _davranis = davranis;
    }

    // Her zaman verilen hatayı fırlatan servis.
    public static SahteServis Hatali(string ad, HataTuru tur) =>
        new(ad, (_, _, _) => throw new CeviriHatasi(tur, ad + " hata verdi: " + tur));

    // Metni "[ad] metin" yapan, her zaman başarılı servis.
    public static SahteServis Basarili(string ad, Dil? algilanan = null) =>
        new(ad, (m, k, h) => new CeviriSonucu(m, "[" + ad + "] " + m, k, h, ad, null, new List<string>(), algilanan));

    public Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        Cagrilar.Add((metin, kaynak, hedef));
        return Task.FromResult(_davranis(metin, kaynak, hedef));
    }
}
