using Translator.Core.Hatalar;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// YedekliCeviriServisi testleri: hangi hatada sıradaki servise geçilir, hangisinde geçilmez.
public class YedekliCeviriServisiTests
{
    private static readonly Dil Tr = DilListesi.KoddanBul("tr")!;
    private static readonly Dil En = DilListesi.KoddanBul("en")!;

    [Theory]
    [InlineData(HataTuru.KotaAsildi)]
    [InlineData(HataTuru.ZamanAsimi)]
    [InlineData(HataTuru.ServisHatasi)]
    [InlineData(HataTuru.GecersizCevap)]
    [InlineData(HataTuru.GecersizGirdi)]
    public async Task Ilk_Servis_Bu_Hatalarda_Ikinciye_Gecilir(HataTuru tur)
    {
        var ilk = SahteServis.Hatali("DeepL", tur);
        var ikinci = SahteServis.Basarili("MyMemory");

        var sonuc = await new YedekliCeviriServisi(new[] { ilk, ikinci }).CevirAsync("Hello", En, Tr);

        Assert.Equal("MyMemory", sonuc.Saglayici);
        Assert.Single(ilk.Cagrilar);
        Assert.Single(ikinci.Cagrilar);
    }

    [Theory]
    [InlineData(HataTuru.BaglantiYok)]
    [InlineData(HataTuru.Iptal)]
    public async Task BaglantiYok_Ve_Iptalde_Ikinci_Denenmez(HataTuru tur)
    {
        var ikinci = SahteServis.Basarili("MyMemory");
        var servis = new YedekliCeviriServisi(new[] { SahteServis.Hatali("DeepL", tur), ikinci });

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("Hello", En, Tr));

        Assert.Equal(tur, hata.Tur);
        Assert.Empty(ikinci.Cagrilar);
    }

    [Fact]
    public async Task Hepsi_Basarisizsa_Son_Hata_Firlatilir()
    {
        var servis = new YedekliCeviriServisi(new[]
        {
            SahteServis.Hatali("DeepL", HataTuru.KotaAsildi),
            SahteServis.Hatali("MyMemory", HataTuru.ServisHatasi)
        });

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("Hello", En, Tr));

        Assert.Equal(HataTuru.ServisHatasi, hata.Tur);
        Assert.Contains("MyMemory", hata.Message);
    }

    [Fact]
    public void Bos_Liste_Kabul_Edilmez()
    {
        Assert.Throws<ArgumentException>(() => new YedekliCeviriServisi(new List<ICeviriServisi>()));
    }
}
