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

    [Fact]
    public void Gecerli_LibreTranslate_Adresi_Varsa_Zincire_Eklenir()
    {
        var servis = CeviriServisiFabrikasi.Kur(new UygulamaAyarlari
        {
            DeepLAnahtari = "sahte",
            LibreTranslateAdresi = "http://localhost:5000"
        });

        Assert.Equal("Yedekli (DeepL → LibreTranslate → MyMemory)", servis.Ad);
    }

    [Theory]
    [InlineData("")]
    [InlineData("adres degil")]
    public void Bos_Ya_Da_Gecersiz_LibreTranslate_Adresi_Yok_Sayilir(string adres)
    {
        var servis = CeviriServisiFabrikasi.Kur(new UygulamaAyarlari { LibreTranslateAdresi = adres });

        Assert.Equal("Yedekli (MyMemory)", servis.Ad);
    }
}
