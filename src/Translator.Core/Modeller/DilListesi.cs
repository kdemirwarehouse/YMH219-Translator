namespace Translator.Core.Modeller;

// Uygulamanın desteklediği hazır dil listesini tutar.
public static class DilListesi
{
    public static readonly IReadOnlyList<Dil> Tumu = new List<Dil>
    {
        new("tr", "Türkçe"),
        new("en", "English"),
        new("de", "Deutsch"),
        new("fr", "Français"),
        new("es", "Español"),
        new("it", "Italiano"),
        new("pt", "Português"),
        new("ru", "Русский"),
        new("ar", "العربية"),
        new("ja", "日本語"),
        new("ko", "한국어"),
        new("zh-CN", "中文"),
    };

    // Koda göre dili bulur (büyük/küçük harf fark etmez); yoksa null döner.
    public static Dil? KoddanBul(string kod)
    {
        return Tumu.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
    }
}
