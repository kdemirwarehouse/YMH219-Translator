using Translator.Core.Hatalar;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// MyMemory'de "dili algıla" özelliğinin testleri (sahte handler, internet yok).
public class MyMemoryOtomatikAlgilamaTests
{
    private static readonly Dil Tr = DilListesi.KoddanBul("tr")!;
    private static readonly Dil En = DilListesi.KoddanBul("en")!;

    private static string Json(string ekstra) =>
        "{ \"responseData\": { \"translatedText\": \"Merhaba\", \"match\": 1" + ekstra + " }, \"responseStatus\": 200 }";

    [Theory]
    [InlineData("en-GB")]
    [InlineData("en")]
    public async Task DetectedLanguage_Varsa_AlgilananDil_Dolar(string kod)
    {
        var handler = SahteHandler.Cevap(Json($", \"detectedLanguage\": \"{kod}\""));

        var sonuc = await new MyMemoryCeviriServisi(new HttpClient(handler)).CevirAsync("Hello", Dil.Otomatik, Tr);

        Assert.Equal(En, sonuc.AlgilananDil);
        Assert.Contains("langpair=autodetect|tr", handler.SonIstek!.RequestUri!.ToString());
    }

    [Fact]
    public async Task DetectedLanguage_Yoksa_Null_Kalir_Ve_Hata_Vermez()
    {
        var sonuc = await new MyMemoryCeviriServisi(new HttpClient(SahteHandler.Cevap(Json(""))))
            .CevirAsync("Hello", Dil.Otomatik, Tr);

        Assert.Null(sonuc.AlgilananDil);
    }

    [Fact]
    public async Task Hedef_Otomatik_Olursa_GecersizGirdi_Ve_Istek_Yok()
    {
        var handler = SahteHandler.Cevap(Json(""));

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(
            () => new MyMemoryCeviriServisi(new HttpClient(handler)).CevirAsync("Hello", En, Dil.Otomatik));

        Assert.Equal(HataTuru.GecersizGirdi, hata.Tur);
        Assert.Equal(0, handler.IstekSayisi);
    }
}
