namespace Translator.Core.Modeller;

// Bir çeviri isteğinin sonucunu taşır (çeviri, diller, hangi API, alternatifler).
public record CeviriSonucu(
    string KaynakMetin,
    string CevrilmisMetin,
    Dil KaynakDil,
    Dil HedefDil,
    string Saglayici,
    double? EslesmeOrani,
    IReadOnlyList<string> Alternatifler,
    Dil? AlgilananDil = null);   // kaynak dil otomatikse API'nin bulduğu dil
