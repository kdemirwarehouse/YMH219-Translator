namespace Translator.Core.Modeller;

// Bir dili temsil eder: API'de kullanılan kod (örn. "tr") ve ekranda görünen ad.
// Otomatik, "dili kendin algıla" anlamına gelen özel bir değerdir (yalnızca kaynak tarafında kullanılır).
public record Dil(string Kod, string Ad)
{
    public static readonly Dil Otomatik = new("autodetect", "🔍 Dili algıla");

    // ComboBox'ta kayıt yerine dil adı görünsün diye ezildi.
    public override string ToString() => Ad;
}
