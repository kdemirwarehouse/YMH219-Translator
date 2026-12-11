using System.Net;
using Translator.Core.Hatalar;
using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// LibreTranslateCeviriServisi testleri (sahte handler, gerçek sunucu yok).
public class LibreTranslateCeviriServisiTests
{
    private static readonly Dil Tr = DilListesi.KoddanBul("tr")!;
    private static readonly Dil En = DilListesi.KoddanBul("en")!;

    private const string Adres = "http://localhost:5000/";

    private static LibreTranslateCeviriServisi Kur(SahteHandler h, string? anahtar = null) =>
        new(new HttpClient(h), Adres, anahtar);

    // İstek gövdesini ve adresini yakalayıp sabit bir cevap döndüren handler.
    private static SahteHandler Yakala(string cevapJson, Action<string, string> yakala) =>
        new(istek =>
        {
            yakala(istek.RequestUri!.ToString(), istek.Content!.ReadAsStringAsync().Result);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(cevapJson) };
        });

    [Fact]
    public async Task Basarili_Cevap_Okunur_Ve_Istek_Dogru_Kurulur()
    {
        string? adres = null, govde = null;
        var handler = Yakala("""{ "translatedText": "Merhaba" }""", (a, g) => { adres = a; govde = g; });

        var sonuc = await Kur(handler, "gizli-test").CevirAsync("Hello", En, Tr);

        Assert.Equal("Merhaba", sonuc.CevrilmisMetin);
        Assert.Equal("LibreTranslate", sonuc.Saglayici);
        Assert.Equal("http://localhost:5000/translate", adres);   // sondaki / tekrarlanmaz
        Assert.Contains("\"source\":\"en\"", govde);
        Assert.Contains("\"target\":\"tr\"", govde);
        Assert.Contains("\"api_key\":\"gizli-test\"", govde);
    }

    [Fact]
    public async Task Anahtar_Yoksa_ApiKey_Gonderilmez()
    {
        string? govde = null;
        var handler = Yakala("""{ "translatedText": "Merhaba" }""", (_, g) => govde = g);

        await Kur(handler).CevirAsync("Hello", En, Tr);

        Assert.DoesNotContain("api_key", govde);
    }

    [Fact]
    public async Task Kaynak_Otomatikse_Auto_Gonderilir_Ve_Algilanan_Dil_Okunur()
    {
        string? govde = null;
        var handler = Yakala("""{ "translatedText": "Merhaba", "detectedLanguage": { "confidence": 90, "language": "en" } }""",
            (_, g) => govde = g);

        var sonuc = await Kur(handler).CevirAsync("Hello", Dil.Otomatik, Tr);

        Assert.Contains("\"source\":\"auto\"", govde);
        Assert.Equal(En, sonuc.AlgilananDil);
    }

    [Fact]
    public void Cince_Zh_Koduna_Eslenir()
    {
        Assert.Equal("zh", LibreTranslateCeviriServisi.LibreKodu(DilListesi.KoddanBul("zh-CN")!));
        Assert.Equal("tr", LibreTranslateCeviriServisi.LibreKodu(Tr));
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests, HataTuru.KotaAsildi)]
    [InlineData(HttpStatusCode.Forbidden, HataTuru.ServisHatasi)]
    [InlineData(HttpStatusCode.BadRequest, HataTuru.ServisHatasi)]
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
            () => Kur(SahteHandler.Cevap("bu json değil")).CevirAsync("Hello", En, Tr));
        Assert.Equal(HataTuru.GecersizCevap, h2.Tur);

        var h3 = await Assert.ThrowsAsync<CeviriHatasi>(
            () => Kur(SahteHandler.Cevap("{ \"baska\": 1 }")).CevirAsync("Hello", En, Tr));
        Assert.Equal(HataTuru.GecersizCevap, h3.Tur);
    }

    [Fact]
    public async Task Gecersiz_Girdilerde_Istek_Atilmaz()
    {
        var handler = SahteHandler.Cevap("""{ "translatedText": "x" }""");
        var servis = Kur(handler);

        var h1 = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("  ", En, Tr));
        var h2 = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("Hello", En, Dil.Otomatik));
        var h3 = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("Hello", En, En));

        Assert.All(new[] { h1, h2, h3 }, h => Assert.Equal(HataTuru.GecersizGirdi, h.Tur));
        Assert.Equal(0, handler.IstekSayisi);
    }

    [Theory]
    [InlineData("http://localhost:5000", true)]
    [InlineData("https://ornek.com/", true)]
    [InlineData("ornek.com", false)]
    [InlineData("ftp://ornek.com", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void GecerliAdresMi_Dogru_Karar_Verir(string? adres, bool beklenen)
    {
        Assert.Equal(beklenen, LibreTranslateCeviriServisi.GecerliAdresMi(adres));
    }

    [Fact]
    public void Gecersiz_Adresle_Servis_Kurulamaz()
    {
        Assert.Throws<ArgumentException>(() => new LibreTranslateCeviriServisi(new HttpClient(), "adres degil"));
    }
}
