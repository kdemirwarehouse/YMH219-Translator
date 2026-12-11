using System.Text.Encodings.Web;
using System.Text.Json;

namespace Translator.Core.Ayarlar;

// Ayar dosyasını okur ve yazar. Okurken dosya yoksa ya da bozuksa uygulama çökmesin diye varsayılan ayarları döner.
public static class AyarOkuyucu
{
    public const string DosyaAdi = "ayarlar.local.json";

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private static readonly JsonSerializerOptions YazmaSecenekleri = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // Okuma ve yazma aynı dosyayı kullanır: uygulama klasöründeki ayarlar.local.json.
    public static string VarsayilanYol() => Path.Combine(AppContext.BaseDirectory, DosyaAdi);

    // yol verilmezse uygulama klasöründeki ayarlar.local.json okunur. Hiçbir durumda exception fırlatmaz.
    public static UygulamaAyarlari Oku(string? yol = null)
    {
        try
        {
            yol ??= VarsayilanYol();
            if (!File.Exists(yol)) return new UygulamaAyarlari();

            var ayarlar = JsonSerializer.Deserialize<UygulamaAyarlari>(File.ReadAllText(yol), Secenekler);
            if (ayarlar is null) return new UygulamaAyarlari();

            // Saçma bir süre yazıldıysa varsayılana dön.
            if (ayarlar.ZamanAsimiSaniye <= 0) ayarlar.ZamanAsimiSaniye = new UygulamaAyarlari().ZamanAsimiSaniye;
            return ayarlar;
        }
        catch (Exception)
        {
            // Bozuk JSON, erişim hatası vb.: sessizce varsayılan.
            return new UygulamaAyarlari();
        }
    }

    // Ayarları dosyaya yazar; başarılıysa true döner. Yazılamazsa (izin yok vb.) exception yerine false döner.
    public static bool Kaydet(UygulamaAyarlari ayarlar, string? yol = null)
    {
        try
        {
            yol ??= VarsayilanYol();

            // Önce geçici dosyaya yaz, sonra yerine taşı: yazarken kapanırsa eski dosya bozulmaz.
            string gecici = yol + ".tmp";
            File.WriteAllText(gecici, JsonSerializer.Serialize(ayarlar, YazmaSecenekleri));
            File.Move(gecici, yol, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
