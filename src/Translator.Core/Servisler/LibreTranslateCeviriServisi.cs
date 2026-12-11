using System.Net.Http.Json;
using System.Text.Json;
using Translator.Core.Hatalar;
using Translator.Core.Modeller;

namespace Translator.Core.Servisler;

// LibreTranslate (açık kaynak, kendi sunucunda çalıştırılabilen çeviri servisi) ile çeviri yapar.
// ICeviriServisi'ni uyguladığı için yeni bir servis eklemek mevcut kodu değiştirmeden mümkün oldu (çok biçimlilik).
public class LibreTranslateCeviriServisi : ICeviriServisi
{
    private readonly HttpClient _http;
    private readonly string _adres;
    private readonly string? _anahtar;

    public string Ad => "LibreTranslate";

    public LibreTranslateCeviriServisi(HttpClient http, string sunucuAdresi, string? anahtar = null)
    {
        if (!GecerliAdresMi(sunucuAdresi))
            throw new ArgumentException("Geçerli bir http/https adresi gerekli.", nameof(sunucuAdresi));

        _http = http;
        _adres = sunucuAdresi.Trim().TrimEnd('/') + "/translate";
        _anahtar = string.IsNullOrWhiteSpace(anahtar) ? null : anahtar.Trim();
    }

    // Ayar penceresi ve fabrika, geçersiz adresle servis kurmamak için bunu kullanır.
    public static bool GecerliAdresMi(string? adres) =>
        Uri.TryCreate(adres?.Trim(), UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    // LibreTranslate Çince için "zh" kullanır; diğer kodlar bizimkiyle aynıdır.
    public static string LibreKodu(Dil dil) => dil.Kod == "zh-CN" ? "zh" : dil.Kod;

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Çevrilecek bir metin girin.");
        if (hedef == Dil.Otomatik)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Hedef dil olarak 'Dili algıla' seçilemez.");
        if (kaynak != Dil.Otomatik && kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi(HataTuru.GecersizGirdi, "Kaynak ve hedef dil aynı olamaz.");

        var govde = new Dictionary<string, object>
        {
            ["q"] = metin,
            ["source"] = kaynak == Dil.Otomatik ? "auto" : LibreKodu(kaynak),
            ["target"] = LibreKodu(hedef),
            ["format"] = "text"
        };
        if (_anahtar != null) govde["api_key"] = _anahtar;

        string json;
        try
        {
            using HttpResponseMessage cevap = await _http.PostAsJsonAsync(_adres, govde, iptal);
            json = await cevap.Content.ReadAsStringAsync(iptal);

            int kod = (int)cevap.StatusCode;
            if (kod == 429)
                throw new CeviriHatasi(HataTuru.KotaAsildi, "LibreTranslate istek sınırı aşıldı. Biraz bekleyip tekrar deneyin.");
            if (kod == 403)
                throw new CeviriHatasi(HataTuru.ServisHatasi, "LibreTranslate API anahtarı geçersiz ya da gerekli.");
            if (kod >= 400)
                throw new CeviriHatasi(HataTuru.ServisHatasi, "LibreTranslate servisi hata verdi (HTTP " + kod + ").");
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

    // translatedText ve (kaynak otomatikse) detectedLanguage.language alanlarını okur.
    private CeviriSonucu CevabiCoz(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);

            if (!belge.RootElement.TryGetProperty("translatedText", out JsonElement ceviriAlani)
                || ceviriAlani.ValueKind != JsonValueKind.String)
                throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden beklenmeyen bir cevap geldi.");

            Dil? algilanan = null;
            if (kaynak == Dil.Otomatik
                && belge.RootElement.TryGetProperty("detectedLanguage", out JsonElement al)
                && al.ValueKind == JsonValueKind.Object
                && al.TryGetProperty("language", out JsonElement dilAlani)
                && dilAlani.ValueKind == JsonValueKind.String)
                algilanan = DilListesi.KoddanBul(dilAlani.GetString());

            return new CeviriSonucu(metin, ceviriAlani.GetString() ?? "", kaynak, hedef, Ad, null,
                new List<string>(), algilanan);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi(HataTuru.GecersizCevap, "Çeviri servisinden okunamayan bir cevap geldi.", ex);
        }
    }
}
