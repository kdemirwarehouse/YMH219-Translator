using System.Text.Json;
using Translator.Core.Gecmis;
using Translator.Core.Modeller;

namespace Translator.Tests;

// GecmisDeposu testleri; her test kendi geçici klasörünü kullanır ve sonunda siler.
public class GecmisDeposuTests : IDisposable
{
    private readonly string _klasor = Path.Combine(Path.GetTempPath(), "ymh219-test-" + Guid.NewGuid());
    private string Yol => Path.Combine(_klasor, "gecmis.json");

    public void Dispose()
    {
        if (Directory.Exists(_klasor)) Directory.Delete(_klasor, true);
    }

    private static CeviriKaydi Kayit(string kaynak, string ceviri = "x", string k = "tr", string h = "en") => new()
    {
        Tarih = DateTime.Now,
        KaynakDilKodu = k,
        HedefDilKodu = h,
        KaynakMetin = kaynak,
        CevrilmisMetin = ceviri,
        Saglayici = "MyMemory"
    };

    [Fact]
    public void Dosya_Yoksa_Yukle_Bos_Liste_Doner()
    {
        var depo = new GecmisDeposu(Yol);
        depo.Yukle();

        Assert.Empty(depo.Kayitlar);
    }

    [Fact]
    public void Ekle_En_Yeniyi_Uste_Koyar_Ve_Dosyaya_Yazar()
    {
        var depo = new GecmisDeposu(Yol);
        depo.Ekle(Kayit("bir"));
        depo.Ekle(Kayit("iki"));

        Assert.Equal(new[] { "iki", "bir" }, depo.Kayitlar.Select(k => k.KaynakMetin));

        var yeniDepo = new GecmisDeposu(Yol);   // dosyadan geri okunur
        yeniDepo.Yukle();
        Assert.Equal(new[] { "iki", "bir" }, yeniDepo.Kayitlar.Select(k => k.KaynakMetin));
    }

    [Fact]
    public void Ayni_Metin_Ve_Dil_Cifti_Kopya_Olusturmaz_Eskiyi_One_Alir()
    {
        var depo = new GecmisDeposu(Yol);
        depo.Ekle(Kayit("merhaba", "hello"));
        depo.Ekle(Kayit("başka"));
        depo.Ekle(Kayit("merhaba", "hi"));   // aynı metin + aynı dil çifti

        Assert.Equal(2, depo.Kayitlar.Count);
        Assert.Equal("merhaba", depo.Kayitlar[0].KaynakMetin);
        Assert.Equal("hi", depo.Kayitlar[0].CevrilmisMetin);
    }

    [Fact]
    public void Farkli_Dil_Cifti_Ayri_Kayit_Sayilir()
    {
        var depo = new GecmisDeposu(Yol);
        depo.Ekle(Kayit("merhaba", "hello", "tr", "en"));
        depo.Ekle(Kayit("merhaba", "hallo", "tr", "de"));

        Assert.Equal(2, depo.Kayitlar.Count);
    }

    [Fact]
    public void Sinir_Asilinca_En_Eski_Silinir()
    {
        var depo = new GecmisDeposu(Yol);
        for (int i = 0; i < GecmisDeposu.EnFazlaKayit + 5; i++)
            depo.Ekle(Kayit("metin " + i));

        Assert.Equal(GecmisDeposu.EnFazlaKayit, depo.Kayitlar.Count);
        Assert.Equal("metin " + (GecmisDeposu.EnFazlaKayit + 4), depo.Kayitlar[0].KaynakMetin);
        Assert.DoesNotContain(depo.Kayitlar, k => k.KaynakMetin == "metin 0");
    }

    [Fact]
    public void Bozuk_Dosyada_Bos_Liste_Doner_Ve_Yedek_Alinir()
    {
        Directory.CreateDirectory(_klasor);
        File.WriteAllText(Yol, "bu json değil {{{");

        var depo = new GecmisDeposu(Yol);
        depo.Yukle();

        Assert.Empty(depo.Kayitlar);
        string yedek = Path.Combine(_klasor, "gecmis.bozuk.json");
        Assert.True(File.Exists(yedek));
        Assert.Equal("bu json değil {{{", File.ReadAllText(yedek));

        depo.Ekle(Kayit("yeni"));   // bozuk dosyadan sonra normal çalışmaya devam eder
        Assert.Single(depo.Kayitlar);
    }

    [Fact]
    public void Sil_Ve_Temizle_Calisir()
    {
        var depo = new GecmisDeposu(Yol);
        depo.Ekle(Kayit("bir"));
        depo.Ekle(Kayit("iki"));

        depo.Sil(Kayit("bir"));
        Assert.Equal(new[] { "iki" }, depo.Kayitlar.Select(k => k.KaynakMetin));

        depo.Temizle();
        Assert.Empty(depo.Kayitlar);

        var yeniDepo = new GecmisDeposu(Yol);
        yeniDepo.Yukle();
        Assert.Empty(yeniDepo.Kayitlar);
    }

    [Fact]
    public void Disa_Aktarma_Txt_Ve_Json_Olarak_Calisir()
    {
        var depo = new GecmisDeposu(Yol);
        depo.Ekle(Kayit("Günaydın", "Good morning"));

        string txt = Path.Combine(_klasor, "disari.txt");
        string json = Path.Combine(_klasor, "disari.json");
        depo.TxtOlarakDisaAktar(txt);
        depo.JsonOlarakDisaAktar(json);

        string txtIcerik = File.ReadAllText(txt);
        Assert.Contains("Günaydın", txtIcerik);
        Assert.Contains("Good morning", txtIcerik);

        var geri = JsonSerializer.Deserialize<List<CeviriKaydi>>(File.ReadAllText(json));
        Assert.Equal("Günaydın", geri![0].KaynakMetin);
    }
}
