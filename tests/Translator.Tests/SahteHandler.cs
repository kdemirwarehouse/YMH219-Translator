namespace Translator.Tests;

// Gerçek internete çıkmadan HTTP cevabı taklit eden sahte handler.
public class SahteHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _cevapUret;

    // Kaç istek atıldığını ve son isteği testte kontrol edebilmek için tutulur.
    public int IstekSayisi { get; private set; }
    public HttpRequestMessage? SonIstek { get; private set; }

    public SahteHandler(Func<HttpRequestMessage, HttpResponseMessage> cevapUret)
    {
        _cevapUret = cevapUret;
    }

    // Sabit bir durum kodu ve gövde döndüren kısayol.
    public static SahteHandler Cevap(string govde, System.Net.HttpStatusCode kod = System.Net.HttpStatusCode.OK)
    {
        return new SahteHandler(_ => new HttpResponseMessage(kod) { Content = new StringContent(govde) });
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
    {
        IstekSayisi++;
        SonIstek = istek;
        return Task.FromResult(_cevapUret(istek));
    }
}
