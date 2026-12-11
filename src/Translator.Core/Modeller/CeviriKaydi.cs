namespace Translator.Core.Modeller;

// Geçmiş listesindeki tek bir satırı temsil eder.
public class CeviriKaydi
{
    public DateTime Tarih { get; set; }
    public string KaynakDilKodu { get; set; } = "";
    public string HedefDilKodu { get; set; } = "";
    public string KaynakMetin { get; set; } = "";
    public string CevrilmisMetin { get; set; } = "";
    public string Saglayici { get; set; } = "";
}
