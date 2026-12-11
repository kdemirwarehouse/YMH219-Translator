using System.Net;
using Translator.Core.Hatalar;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// DeepLCeviriServisi testleri: dil eşlemesi, istek biçimi, hata eşlemesi (sahte handler).
public class DeepLCeviriServisiTests
{
    private static readonly Dil Tr = DilListesi.KoddanBul("tr")!;
    private static readonly Dil En = DilListesi.KoddanBul("en")!;

    private const string BasariliJson = """{ "translations": [ { "detected_source_language": "EN", "text": "Merhaba" } ] }""";

    private static DeepLCeviriServisi Kur(SahteHandler h) => new(new HttpClient(h), "gizli-test-anahtari");

    [Theory]
    [InlineData("tr", false, "TR")]
    [InlineData("en", false, "EN")]
    [InlineData("en", true, "EN-US")]
    [InlineData("pt", false, "PT")]
    [InlineData("pt", true, "PT-PT")]
    [InlineData("zh-CN", true, "ZH")]
    [InlineData("ja", true, "JA")]
    public void DilKodu_Dogru_Eslenir(string kod, bool hedefMi, string beklenen)
    {
        Assert.Equal(beklenen, DeepLCeviriServisi.DeepLKodu(DilListesi.KoddanBul(kod)!, hedefMi));
    }

    [Fact]
    public void Desteklenmeyen_Dil_GecersizGirdi_Atar()
    {
        var hata = Assert.Throws<CeviriHatasi>(() => DeepLCeviriServisi.DeepLKodu(new Dil("hi", "Hindi"), true));

        Assert.Equal(HataTuru.GecersizGirdi, hata.Tur);
    }

    [Fact]
    public async Task Basarili_Cevap_Okunur_Ve_Istek_Dogru_Kurulur()
    {
        string? govde = null;
        var handler = new SahteHandler(istek =>
        {
            govde = istek.Content!.ReadAsStringAsync().Result;
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(BasariliJson) };
        });

        var sonuc = await Kur(handler).CevirAsync("Hello", En, Tr);

        Assert.Equal("Merhaba", sonuc.CevrilmisMetin);
        Assert.Equal("DeepL", sonuc.Saglayici);
        Assert.Contains("\"target_lang\":\"TR\"", govde);
        Assert.Contains("\"source_lang\":\"EN\"", govde);
        Assert.Equal("DeepL-Auth-Key gizli-test-anahtari",
            handler.SonIstek!.Headers.GetValues("Authorization").Single());
    }

    [Fact]
    public async Task Kaynak_Otomatikse_SourceLang_Gonderilmez_Ve_Algilanan_Dil_Okunur()
    {
        string? govde = null;
        var handler = new SahteHandler(istek =>
        {
            govde = istek.Content!.ReadAsStringAsync().Result;
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(BasariliJson) };
        });

        var sonuc = await Kur(handler).CevirAsync("Hello", Dil.Otomatik, Tr);

        Assert.DoesNotContain("source_lang", govde);
        Assert.Equal(En, sonuc.AlgilananDil);
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, HataTuru.ServisHatasi)]
    [InlineData((HttpStatusCode)456, HataTuru.KotaAsildi)]
    [InlineData(HttpStatusCode.InternalServerError, HataTuru.ServisHatasi)]
    public async Task Http_Hata_Kodlari_Eslenir(HttpStatusCode kod, HataTuru beklenen)
    {
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(
            () => Kur(SahteHandler.Cevap("{}", kod)).CevirAsync("Hello", En, Tr));

        Assert.Equal(beklenen, hata.Tur);
    }

    [Fact]
    public async Task Baglanti_Yoksa_BaglantiYok_Ve_Bozuk_Json_GecersizCevap()
    {
        var yok = new SahteHandler(_ => throw new HttpRequestException());
        var h1 = await Assert.ThrowsAsync<CeviriHatasi>(() => Kur(yok).CevirAsync("Hello", En, Tr));
        Assert.Equal(HataTuru.BaglantiYok, h1.Tur);

        var h2 = await Assert.ThrowsAsync<CeviriHatasi>(
            () => Kur(SahteHandler.Cevap("{ \"translations\": [] }")).CevirAsync("Hello", En, Tr));
        Assert.Equal(HataTuru.GecersizCevap, h2.Tur);
    }

    [Fact]
    public async Task Hedef_Otomatik_Veya_Desteklenmeyen_Dil_Istek_Atmadan_GecersizGirdi()
    {
        var handler = SahteHandler.Cevap(BasariliJson);
        var servis = Kur(handler);

        var h1 = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("Hello", En, Dil.Otomatik));
        var h2 = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("Hello", En, new Dil("hi", "Hindi")));

        Assert.Equal(HataTuru.GecersizGirdi, h1.Tur);
        Assert.Equal(HataTuru.GecersizGirdi, h2.Tur);
        Assert.Equal(0, handler.IstekSayisi);
    }
}
