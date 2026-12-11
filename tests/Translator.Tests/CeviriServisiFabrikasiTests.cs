using Translator.Core.Ayarlar;
using Translator.Core.Servisler;

namespace Translator.Tests;

// Fabrikanın anahtara göre doğru zinciri kurduğunu Ad özelliği üzerinden sınar (istek atılmaz).
public class CeviriServisiFabrikasiTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Anahtar_Yoksa_Sadece_MyMemory_Kullanilir(string? anahtar)
    {
        var servis = CeviriServisiFabrikasi.Kur(new UygulamaAyarlari { DeepLAnahtari = anahtar });

        Assert.Equal("Yedekli (MyMemory)", servis.Ad);
    }

    [Fact]
    public void Anahtar_Varsa_Once_DeepL_Sonra_MyMemory_Denenir()
    {
        var servis = CeviriServisiFabrikasi.Kur(new UygulamaAyarlari { DeepLAnahtari = "sahte" });

        Assert.Equal("Yedekli (DeepL → MyMemory)", servis.Ad);
    }
}
