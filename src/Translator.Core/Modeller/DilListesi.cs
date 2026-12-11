namespace Translator.Core.Modeller;

// Uygulamanın desteklediği hazır dil listesini tutar.
public static class DilListesi
{
    // Tumu kaynak ComboBox'ı içindir (en başta "Dili algıla" var).
    public static readonly IReadOnlyList<Dil> Tumu = new List<Dil>
    {
        Dil.Otomatik,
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

    // HedefDiller hedef ComboBox'ı içindir (Otomatik hariç).
    public static readonly IReadOnlyList<Dil> HedefDiller = Tumu.Where(d => d != Dil.Otomatik).ToList();

    // Koda göre dili bulur (büyük/küçük harf fark etmez); yoksa null döner.
    // "en-GB" gibi bölgeli kodlar da "en" ile eşleşir (API'ler dili böyle bildirebiliyor).
    public static Dil? KoddanBul(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod)) return null;

        Dil? tam = HedefDiller.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
        if (tam != null) return tam;

        string ana = AnaKod(kod);
        return HedefDiller.FirstOrDefault(d => string.Equals(AnaKod(d.Kod), ana, StringComparison.OrdinalIgnoreCase));
    }

    // "zh-CN" -> "zh"
    private static string AnaKod(string kod) => kod.Split('-')[0];
}
