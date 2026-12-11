using Translator.Core.Modeller;

namespace Translator.Tests;

// DilListesi'nin dil bulma ve Otomatik dil kurallarını sınar.
public class DilListesiTests
{
    [Theory]
    [InlineData("en", "en")]
    [InlineData("en-GB", "en")]
    [InlineData("EN", "en")]
    [InlineData("ZH", "zh-CN")]
    [InlineData("zh-CN", "zh-CN")]
    public void KoddanBul_Bolgeli_Ve_Buyuk_Harfli_Kodlari_Eslestirir(string girdi, string beklenenKod)
    {
        Assert.Equal(beklenenKod, DilListesi.KoddanBul(girdi)?.Kod);
    }

    [Fact]
    public void KoddanBul_Bilinmeyen_Veya_Bos_Null_Doner()
    {
        Assert.Null(DilListesi.KoddanBul("xx"));
        Assert.Null(DilListesi.KoddanBul(null));
    }

    [Fact]
    public void Otomatik_Kaynak_Listesinde_En_Basta_Ama_Hedef_Listesinde_Yok()
    {
        Assert.Equal(Dil.Otomatik, DilListesi.Tumu[0]);
        Assert.DoesNotContain(Dil.Otomatik, DilListesi.HedefDiller);
        Assert.Null(DilListesi.KoddanBul("autodetect"));
    }
}
