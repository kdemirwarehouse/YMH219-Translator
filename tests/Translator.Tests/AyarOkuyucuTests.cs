using Translator.Core.Ayarlar;

namespace Translator.Tests;

// AyarOkuyucu testleri: hatalı durumlarda varsayılan ayar dönmeli, exception fırlamamalı.
public class AyarOkuyucuTests
{
    private static string GeciciDosya(string icerik)
    {
        string yol = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        File.WriteAllText(yol, icerik);
        return yol;
    }

    [Fact]
    public void Dosya_Yoksa_Varsayilan_Doner()
    {
        var ayar = AyarOkuyucu.Oku(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));

        Assert.Null(ayar.DeepLAnahtari);
        Assert.Equal(15, ayar.ZamanAsimiSaniye);
    }

    [Theory]
    [InlineData("bu json değil {{{")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ \"ZamanAsimiSaniye\": \"on\" }")]
    public void Bozuk_Dosya_Varsayilan_Doner(string icerik)
    {
        string yol = GeciciDosya(icerik);
        try
        {
            var ayar = AyarOkuyucu.Oku(yol);

            Assert.Null(ayar.DeepLAnahtari);
            Assert.Equal(15, ayar.ZamanAsimiSaniye);
        }
        finally { File.Delete(yol); }
    }

    [Fact]
    public void Gecerli_Dosya_Okunur()
    {
        string yol = GeciciDosya("{ \"DeepLAnahtari\": \"test-anahtar\", \"ZamanAsimiSaniye\": 30 }");
        try
        {
            var ayar = AyarOkuyucu.Oku(yol);

            Assert.Equal("test-anahtar", ayar.DeepLAnahtari);
            Assert.Equal(30, ayar.ZamanAsimiSaniye);
        }
        finally { File.Delete(yol); }
    }

    [Fact]
    public void Sifir_Veya_Negatif_Sure_Varsayilana_Doner()
    {
        string yol = GeciciDosya("{ \"ZamanAsimiSaniye\": 0 }");
        try { Assert.Equal(15, AyarOkuyucu.Oku(yol).ZamanAsimiSaniye); }
        finally { File.Delete(yol); }
    }

    [Fact]
    public void Kaydet_Sonra_Oku_Ayni_Ayarlari_Verir()
    {
        string yol = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            var ayar = new UygulamaAyarlari
            {
                DeepLAnahtari = "test-anahtar",
                LibreTranslateAdresi = "http://localhost:5000",
                ZamanAsimiSaniye = 25,
                SonKaynakDil = "autodetect",
                SonHedefDil = "de"
            };

            Assert.True(AyarOkuyucu.Kaydet(ayar, yol));
            var geri = AyarOkuyucu.Oku(yol);

            Assert.Equal("test-anahtar", geri.DeepLAnahtari);
            Assert.Equal("http://localhost:5000", geri.LibreTranslateAdresi);
            Assert.Equal(25, geri.ZamanAsimiSaniye);
            Assert.Equal("autodetect", geri.SonKaynakDil);
            Assert.Equal("de", geri.SonHedefDil);
        }
        finally { File.Delete(yol); }
    }

    [Fact]
    public void Yazilamayan_Yola_Kaydet_Exception_Yerine_False_Doner()
    {
        // Var olmayan bir klasöre yazılamaz.
        string yol = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "ayar.json");

        Assert.False(AyarOkuyucu.Kaydet(new UygulamaAyarlari(), yol));
    }

    [Fact]
    public void Kopyala_Asil_Ayari_Degistirmez()
    {
        var asil = new UygulamaAyarlari { ZamanAsimiSaniye = 15 };
        var kopya = asil.Kopyala();
        kopya.ZamanAsimiSaniye = 40;

        Assert.Equal(15, asil.ZamanAsimiSaniye);
    }
}
