using System.Net;
using Translator.Core.Hatalar;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// MyMemoryCeviriServisi için testler; hepsi sahte handler ile çalışır, internet kullanılmaz.
public class MyMemoryCeviriServisiTests
{
    private static readonly Dil Tr = new("tr", "Türkçe");
    private static readonly Dil En = new("en", "English");

    private static MyMemoryCeviriServisi ServisKur(SahteHandler handler)
    {
        return new MyMemoryCeviriServisi(new HttpClient(handler));
    }

    [Fact]
    public async Task Basarili_Cevap_Ceviri_Ve_Alternatifleri_Doner()
    {
        string json = """
        {
          "responseData": { "translatedText": "It&#39;s a book", "match": 0.98 },
          "responseStatus": 200,
          "matches": [
            { "translation": "It's a book" },
            { "translation": "This is a book" },
            { "translation": "That is a book" }
          ]
        }
        """;
        var handler = SahteHandler.Cevap(json);

        CeviriSonucu sonuc = await ServisKur(handler).CevirAsync("Bu bir kitap", Tr, En);

        Assert.Equal("It's a book", sonuc.CevrilmisMetin);   // HTML entity çözülmeli
        Assert.Equal("MyMemory", sonuc.Saglayici);
        Assert.Equal(0.98, sonuc.EslesmeOrani);
        // Çeviriyle aynı olan öneri atlanır.
        Assert.Equal(new[] { "This is a book", "That is a book" }, sonuc.Alternatifler);
        Assert.Contains("langpair=tr|en", handler.SonIstek!.RequestUri!.ToString());
    }

    [Fact]
    public async Task ResponseStatus_String_Gelse_De_Calisir()
    {
        string json = """{ "responseData": { "translatedText": "Hello", "match": "1" }, "responseStatus": "200" }""";

        CeviriSonucu sonuc = await ServisKur(SahteHandler.Cevap(json)).CevirAsync("Merhaba", Tr, En);

        Assert.Equal("Hello", sonuc.CevrilmisMetin);
        Assert.Equal(1.0, sonuc.EslesmeOrani);
    }

    [Fact]
    public async Task Baglanti_Hatasi_BaglantiYok_Olur()
    {
        var handler = new SahteHandler(_ => throw new HttpRequestException("ağ yok"));

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => ServisKur(handler).CevirAsync("Merhaba", Tr, En));

        Assert.Equal(HataTuru.BaglantiYok, hata.Tur);
    }

    [Fact]
    public async Task Http429_KotaAsildi_Olur()
    {
        var handler = SahteHandler.Cevap("{}", HttpStatusCode.TooManyRequests);

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => ServisKur(handler).CevirAsync("Merhaba", Tr, En));

        Assert.Equal(HataTuru.KotaAsildi, hata.Tur);
    }

    [Fact]
    public async Task Bozuk_Json_GecersizCevap_Olur()
    {
        var handler = SahteHandler.Cevap("bu json değil {{{");

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => ServisKur(handler).CevirAsync("Merhaba", Tr, En));

        Assert.Equal(HataTuru.GecersizCevap, hata.Tur);
    }

    [Fact]
    public async Task Bos_Metin_GecersizGirdi_Olur_Ve_Istek_Atilmaz()
    {
        var handler = SahteHandler.Cevap("{}");

        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => ServisKur(handler).CevirAsync("   ", Tr, En));

        Assert.Equal(HataTuru.GecersizGirdi, hata.Tur);
        Assert.Equal(0, handler.IstekSayisi);
    }
}
