using System.Net;
using System.Text;
using System.Text.Json;
using Translator.Core.Hatalar;
using Translator.Core.Modeller;

namespace Translator.Core.Servisler;

// MyMemory API'sine istek atıp cevabı CeviriSonucu'na çeviren servis.
// HttpClient dışarıdan verilir; böylece testlerde sahte handler kullanabiliriz.
public class MyMemoryCeviriServisi : ICeviriServisi
{
    // MyMemory tek istekte en fazla 500 bayt (UTF-8) kabul eder.
    public const int EnFazlaBayt = 500;

    private const int EnFazlaAlternatif = 5;

    private readonly HttpClient _http;

    public string Ad => "MyMemory";

    public MyMemoryCeviriServisi(HttpClient http)
    {
        _http = http;
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        // Girdi kontrolleri: hatalıysa hiç istek atılmaz.
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Çevrilecek bir metin girin.");
        if (hedef == Dil.Otomatik)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Hedef dil olarak 'Dili algıla' seçilemez.");
        if (kaynak != Dil.Otomatik && kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Kaynak ve hedef dil aynı olamaz.");
        if (Encoding.UTF8.GetByteCount(metin) > EnFazlaBayt)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Metin çok uzun. En fazla 500 bayt çevrilebilir.");

        string url = "https://api.mymemory.translated.net/get?q=" + Uri.EscapeDataString(metin)
                   + "&langpair=" + kaynak.Kod + "|" + hedef.Kod;

        string govde;
        try
        {
            using HttpResponseMessage cevap = await _http.GetAsync(url, iptal);
            govde = await cevap.Content.ReadAsStringAsync(iptal);

            int kod = (int)cevap.StatusCode;
            if (kod == 429)
                throw new CeviriHatasi(HataTuru.KotaAsildi, "Günlük çeviri kotası doldu. Daha sonra tekrar deneyin.");
            if (kod >= 400)
                throw new CeviriHatasi(HataTuru.ServisHatasi, "Çeviri servisi hata verdi (HTTP " + kod + ").");
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(HataTuru.BaglantiYok,
                "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (OperationCanceledException ex)
        {
            // Kullanıcı iptal ettiyse Iptal; değilse HttpClient zaman aşımına uğramıştır.
            if (iptal.IsCancellationRequested)
                throw new CeviriHatasi(HataTuru.Iptal, "Çeviri iptal edildi.", ex);
            throw new CeviriHatasi(HataTuru.ZamanAsimi, "Çeviri servisi zamanında cevap vermedi.", ex);
        }

        return CevabiCoz(govde, metin, kaynak, hedef);
    }

    // JSON cevabını okuyup CeviriSonucu üretir.
    private CeviriSonucu CevabiCoz(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            if (!kok.TryGetProperty("responseData", out JsonElement veri) ||
                !veri.TryGetProperty("translatedText", out JsonElement ceviriAlani) ||
                ceviriAlani.ValueKind != JsonValueKind.String)
                throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden beklenmeyen bir cevap geldi.");

            string ceviri = ceviriAlani.GetString() ?? "";

            // Durum kodu sayı ya da string ("200") olarak gelebilir.
            int? durum = kok.TryGetProperty("responseStatus", out JsonElement d) ? SayiOku(d) : null;
            string detay = kok.TryGetProperty("responseDetails", out JsonElement dt) && dt.ValueKind == JsonValueKind.String
                ? dt.GetString() ?? "" : "";

            if (durum == 429 || ceviri.Contains("QUOTA", StringComparison.OrdinalIgnoreCase)
                             || detay.Contains("QUOTA", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi(HataTuru.KotaAsildi, "Günlük çeviri kotası doldu. Daha sonra tekrar deneyin.");
            if (durum is not null && durum != 200)
                throw new CeviriHatasi(HataTuru.ServisHatasi, "Çeviri servisi hata verdi (kod " + durum + ").");

            ceviri = WebUtility.HtmlDecode(ceviri);

            // Kaynak otomatikse MyMemory algıladığı dili detectedLanguage alanında bildirebilir (yoksa null kalır).
            Dil? algilanan = null;
            if (kaynak == Dil.Otomatik && veri.TryGetProperty("detectedLanguage", out JsonElement al)
                && al.ValueKind == JsonValueKind.String)
                algilanan = DilListesi.KoddanBul(al.GetString());
            double? eslesme = veri.TryGetProperty("match", out JsonElement m) ? OndalikOku(m) : null;

            return new CeviriSonucu(metin, ceviri, kaynak, hedef, Ad, eslesme, AlternatifleriBul(kok, ceviri), algilanan);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden okunamayan bir cevap geldi.", ex);
        }
    }

    // matches dizisinden, çeviriden farklı olan ilk 5 öneriyi alır.
    private static List<string> AlternatifleriBul(JsonElement kok, string ceviri)
    {
        var liste = new List<string>();
        if (!kok.TryGetProperty("matches", out JsonElement matches) || matches.ValueKind != JsonValueKind.Array)
            return liste;

        foreach (JsonElement oge in matches.EnumerateArray())
        {
            if (!oge.TryGetProperty("translation", out JsonElement t) || t.ValueKind != JsonValueKind.String)
                continue;

            string oneri = WebUtility.HtmlDecode(t.GetString() ?? "");
            if (oneri != ceviri && !liste.Contains(oneri))
                liste.Add(oneri);
            if (liste.Count == EnFazlaAlternatif)
                break;
        }
        return liste;
    }

    // Sayı ya da sayı içeren string'i int'e çevirir; olmazsa null.
    private static int? SayiOku(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out int n)) return n;
        if (e.ValueKind == JsonValueKind.String && int.TryParse(e.GetString(), out int s)) return s;
        return null;
    }

    // Sayı ya da string'i double'a çevirir; olmazsa null.
    private static double? OndalikOku(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Number) return e.GetDouble();
        if (e.ValueKind == JsonValueKind.String &&
            double.TryParse(e.GetString(), System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out double s)) return s;
        return null;
    }
}
