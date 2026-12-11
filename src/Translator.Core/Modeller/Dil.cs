namespace Translator.Core.Modeller;

// Bir dili temsil eder: API'de kullanılan kod (örn. "tr") ve ekranda görünen ad.
public record Dil(string Kod, string Ad)
{
    // ComboBox'ta kayıt yerine dil adı görünsün diye ezildi.
    public override string ToString() => Ad;
}
