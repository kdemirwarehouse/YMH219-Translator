using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Translator.Core.Hatalar;
using Translator.Core.Modeller;

namespace Translator.Core.Servisler;

// DeepL API Free ile çeviri yapan servis (ICeviriServisi'ni uygular: çok biçimlilik sayesinde MyMemory ile aynı şekilde kullanılır).
public class DeepLCeviriServisi : ICeviriServisi
{
    private const string Adres = "https://api-free.deepl.com/v2/translate";

    // Bizim dil kodu -> DeepL kodu. Listede olmayan dil desteklenmez.
    private static readonly Dictionary<string, string> Kodlar = new(StringComparer.OrdinalIgnoreCase)
    {
        ["tr"] = "TR", ["en"] = "EN", ["de"] = "DE", ["fr"] = "FR", ["es"] = "ES", ["it"] = "IT",
        ["pt"] = "PT", ["ru"] = "RU", ["ar"] = "AR", ["ja"] = "JA", ["ko"] = "KO", ["zh-CN"] = "ZH"
    };

    private readonly HttpClient _http;
    private readonly string _anahtar;

    public string Ad => "DeepL";

    public DeepLCeviriServisi(HttpClient http, string anahtar)
    {
        if (string.IsNullOrWhiteSpace(anahtar))
            throw new ArgumentException("DeepL anahtarı boş olamaz.", nameof(anahtar));
        _http = http;
        _anahtar = anahtar;
    }

    // Dil kodunu DeepL biçimine çevirir. Hedefte İngilizce "EN-US", Portekizce "PT-PT" olmalıdır.
    // Desteklenmeyen dilde GecersizGirdi fırlatır; yedekleyici bu durumda diğer servise geçer.
    public static string DeepLKodu(Dil dil, bool hedefMi)
    {
        if (!Kodlar.TryGetValue(dil.Kod, out string? kod))
            throw new CeviriHatasi(HataTuru.GecersizGirdi, dil.Ad + " dili DeepL tarafından desteklenmiyor.");

        if (hedefMi && kod == "EN") return "EN-US";
        if (hedefMi && kod == "PT") return "PT-PT";
        return kod;
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Çevrilecek bir metin girin.");
        if (hedef == Dil.Otomatik)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Hedef dil olarak 'Dili algıla' seçilemez.");
        if (kaynak != Dil.Otomatik && kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Kaynak ve hedef dil aynı olamaz.");

        // Kaynak otomatikse source_lang hiç gönderilmez; DeepL kendisi algılar.
        var govde = new Dictionary<string, object>
        {
            ["text"] = new[] { metin },
            ["target_lang"] = DeepLKodu(hedef, hedefMi: true)
        };
        if (kaynak != Dil.Otomatik)
            govde["source_lang"] = DeepLKodu(kaynak, hedefMi: false);

        // Anahtar, paylaşılan HttpClient'a değil sadece bu isteğe yazılır.
        using var istek = new HttpRequestMessage(HttpMethod.Post, Adres) { Content = JsonContent.Create(govde) };
        istek.Headers.TryAddWithoutValidation("Authorization", "DeepL-Auth-Key " + _anahtar);

        string json;
        try
        {
            using HttpResponseMessage cevap = await _http.SendAsync(istek, iptal);
            json = await cevap.Content.ReadAsStringAsync(iptal);

            int kod = (int)cevap.StatusCode;
            if (kod == 456 || kod == 429)
                throw new CeviriHatasi(HataTuru.KotaAsildi, "DeepL çeviri kotası doldu.");
            if (kod == 403)
                throw new CeviriHatasi(HataTuru.ServisHatasi, "DeepL API anahtarı geçersiz.");
            if (kod >= 400)
                throw new CeviriHatasi(HataTuru.ServisHatasi, "DeepL servisi hata verdi (HTTP " + kod + ").");
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(HataTuru.BaglantiYok,
                "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (OperationCanceledException ex)
        {
            if (iptal.IsCancellationRequested)
                throw new CeviriHatasi(HataTuru.Iptal, "Çeviri iptal edildi.", ex);
            throw new CeviriHatasi(HataTuru.ZamanAsimi, "Çeviri servisi zamanında cevap vermedi.", ex);
        }

        return CevabiCoz(json, metin, kaynak, hedef);
    }

    // translations[0].text ve detected_source_language alanlarını okur.
    private CeviriSonucu CevabiCoz(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);

            if (!belge.RootElement.TryGetProperty("translations", out JsonElement liste)
                || liste.ValueKind != JsonValueKind.Array || liste.GetArrayLength() == 0
                || !liste[0].TryGetProperty("text", out JsonElement metinAlani)
                || metinAlani.ValueKind != JsonValueKind.String)
                throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden beklenmeyen bir cevap geldi.");

            string ceviri = metinAlani.GetString() ?? "";

            Dil? algilanan = null;
            if (kaynak == Dil.Otomatik && liste[0].TryGetProperty("detected_source_language", out JsonElement al)
                && al.ValueKind == JsonValueKind.String)
                algilanan = DilListesi.KoddanBul(al.GetString());

            return new CeviriSonucu(metin, ceviri, kaynak, hedef, Ad, null, new List<string>(), algilanan);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden okunamayan bir cevap geldi.", ex);
        }
    }
}
