using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Translator.Core.Modeller;

namespace Translator.Core.Gecmis;

// Çeviri geçmişini bir JSON dosyasında saklar (kapsülleme: liste ve dosya işleri formdan gizlidir).
// Dosya yolu dışarıdan verilir; böylece testlerde geçici klasör kullanılabilir.
public class GecmisDeposu
{
    public const int EnFazlaKayit = 200;

    // Türkçe karakterler ü gibi kaçışlanmasın, dosya okunabilir kalsın.
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _yol;
    private List<CeviriKaydi> _kayitlar = new();

    public GecmisDeposu(string yol)
    {
        _yol = yol;
    }

    // Uygulamadaki varsayılan dosya yolu: %LocalAppData%\YMH219-Translator\gecmis.json
    public static string VarsayilanYol() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                     "YMH219-Translator", "gecmis.json");

    // En yeni kayıt en üstte (0. sırada).
    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar.AsReadOnly();

    // Dosyadan okur. Dosya yoksa ya da bozuksa boş liste ile başlar; bozuk dosya gecmis.bozuk.json olarak saklanır.
    public void Yukle()
    {
        _kayitlar = new List<CeviriKaydi>();
        if (!File.Exists(_yol)) return;

        try
        {
            var liste = JsonSerializer.Deserialize<List<CeviriKaydi>>(File.ReadAllText(_yol), Secenekler);
            if (liste is null) throw new JsonException("Dosya boş ya da geçersiz.");

            _kayitlar = liste.Where(k => k != null).OrderByDescending(k => k.Tarih).Take(EnFazlaKayit).ToList();
        }
        catch (JsonException)
        {
            BozukDosyayiYedekle();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Dosya okunamadı (kilitli vb.): geçmiş boş başlar, dosyaya dokunulmaz.
        }
    }

    // Yeni kaydı en üste ekler. Aynı metin + dil çifti varsa eskisi silinir (kopya olmaz, kayıt öne alınır).
    public void Ekle(CeviriKaydi kayit)
    {
        _kayitlar.RemoveAll(k => AyniCeviri(k, kayit));
        _kayitlar.Insert(0, kayit);

        if (_kayitlar.Count > EnFazlaKayit)
            _kayitlar.RemoveRange(EnFazlaKayit, _kayitlar.Count - EnFazlaKayit);   // en eskiler sondadır

        Kaydet();
    }

    public void Sil(CeviriKaydi kayit)
    {
        _kayitlar.RemoveAll(k => AyniCeviri(k, kayit));
        Kaydet();
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Kaydet();
    }

    // Okunabilir düz metin olarak dışa aktarır.
    public void TxtOlarakDisaAktar(string yol)
    {
        var sb = new StringBuilder();
        foreach (CeviriKaydi k in _kayitlar)
        {
            sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm}] {k.KaynakDilKodu} → {k.HedefDilKodu} ({k.Saglayici})");
            sb.AppendLine(k.KaynakMetin);
            sb.AppendLine("→ " + k.CevrilmisMetin);
            sb.AppendLine();
        }
        File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public void JsonOlarakDisaAktar(string yol)
    {
        File.WriteAllText(yol, JsonSerializer.Serialize(_kayitlar, Secenekler));
    }

    // İki kayıt "aynı çeviri" mi: kaynak metin + dil çifti eşit mi.
    private static bool AyniCeviri(CeviriKaydi a, CeviriKaydi b) =>
        a.KaynakMetin == b.KaynakMetin &&
        a.KaynakDilKodu == b.KaynakDilKodu &&
        a.HedefDilKodu == b.HedefDilKodu;

    // Geçmiş önemsiz bir veri; diske yazılamazsa uygulama çökmesin, kayıtlar bellekte kalsın.
    private void Kaydet()
    {
        try
        {
            string? klasor = Path.GetDirectoryName(_yol);
            if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);

            // Önce geçici dosyaya yaz, sonra yerine taşı: yazarken kapanırsa eski dosya bozulmaz.
            string gecici = _yol + ".tmp";
            File.WriteAllText(gecici, JsonSerializer.Serialize(_kayitlar, Secenekler));
            File.Move(gecici, _yol, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    private void BozukDosyayiYedekle()
    {
        try
        {
            string klasor = Path.GetDirectoryName(_yol) ?? "";
            File.Copy(_yol, Path.Combine(klasor, "gecmis.bozuk.json"), overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
