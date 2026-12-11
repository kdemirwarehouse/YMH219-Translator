using System.Text.Json;

namespace Translator.Core.Ayarlar;

// Ayar dosyasını okur. Dosya yoksa ya da bozuksa uygulama çökmesin diye varsayılan ayarları döner.
public static class AyarOkuyucu
{
    public const string DosyaAdi = "ayarlar.local.json";

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    // yol verilmezse uygulama klasöründeki ayarlar.local.json okunur. Hiçbir durumda exception fırlatmaz.
    public static UygulamaAyarlari Oku(string? yol = null)
    {
        try
        {
            yol ??= Path.Combine(AppContext.BaseDirectory, DosyaAdi);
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
}
