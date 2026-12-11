using Translator.Core.Modeller;
using Translator.Core.Servisler;

namespace Translator.Tests;

// ParcaliCeviriServisi testleri: sıralı gönderim, birleştirme, ilerleme, dil algılama.
public class ParcaliCeviriServisiTests
{
    private static readonly Dil Tr = DilListesi.KoddanBul("tr")!;
    private static readonly Dil En = DilListesi.KoddanBul("en")!;

    // 450 baytı aşan, iki cümleli bir metin.
    private static readonly string UzunMetin = new string('a', 300) + ". " + new string('b', 300) + ".";

    [Fact]
    public async Task Kisa_Metin_Dogrudan_Iletilir()
    {
        var ic = SahteServis.Basarili("X");

        var sonuc = await new ParcaliCeviriServisi(ic).CevirAsync("Merhaba", Tr, En);

        Assert.Single(ic.Cagrilar);
        Assert.Equal("Merhaba", ic.Cagrilar[0].Metin);
        Assert.Equal("[X] Merhaba", sonuc.CevrilmisMetin);
    }

    [Fact]
    public async Task Uzun_Metin_Parcalara_Bolunur_Sirayla_Gonderilir_Ve_Birlestirilir()
    {
        var ic = SahteServis.Basarili("X");

        var sonuc = await new ParcaliCeviriServisi(ic).CevirAsync(UzunMetin, Tr, En);

        Assert.Equal(2, ic.Cagrilar.Count);
        Assert.StartsWith("aaa", ic.Cagrilar[0].Metin);   // sıra korunur
        Assert.StartsWith("bbb", ic.Cagrilar[1].Metin);
        Assert.Equal("[X] " + ic.Cagrilar[0].Metin + " [X] " + ic.Cagrilar[1].Metin, sonuc.CevrilmisMetin);
        Assert.Equal("X", sonuc.Saglayici);
        Assert.Equal(UzunMetin, sonuc.KaynakMetin);
    }

    [Fact]
    public async Task Ilerleme_Her_Parcadan_Sonra_Bildirilir()
    {
        var ic = SahteServis.Basarili("X");
        var ilerleme = new List<(int bitti, int toplam)>();
        var senkron = new SenkronIlerleme(p => ilerleme.Add(p));

        await new ParcaliCeviriServisi(ic).CevirAsync(UzunMetin, Tr, En, senkron);

        Assert.Equal(new[] { (1, 2), (2, 2) }, ilerleme);
    }

    [Fact]
    public async Task Otomatik_Algilamada_Ikinci_Parca_Ilkin_Algiladigi_Dili_Kaynak_Alir()
    {
        var ic = SahteServis.Basarili("X", algilanan: En);

        var sonuc = await new ParcaliCeviriServisi(ic).CevirAsync(UzunMetin, Dil.Otomatik, Tr);

        Assert.Equal(Dil.Otomatik, ic.Cagrilar[0].Kaynak);
        Assert.Equal(En, ic.Cagrilar[1].Kaynak);
        Assert.Equal(En, sonuc.AlgilananDil);
    }

    [Fact]
    public async Task Algilanan_Dil_Hedefle_Aynisa_Kalan_Parcalar_Cevrilmez()
    {
        var ic = SahteServis.Basarili("X", algilanan: Tr);

        var sonuc = await new ParcaliCeviriServisi(ic).CevirAsync(UzunMetin, Dil.Otomatik, Tr);

        Assert.Single(ic.Cagrilar);   // ikinci parça zaten hedef dilde
        Assert.EndsWith("bbb.", sonuc.CevrilmisMetin);
        Assert.Equal(Tr, sonuc.AlgilananDil);
    }

    [Fact]
    public async Task Parca_Sonundaki_Satir_Sonlari_Korunur()
    {
        var ic = SahteServis.Basarili("X");
        string metin = new string('a', 300) + ".\n\n" + new string('b', 300) + ".";

        var sonuc = await new ParcaliCeviriServisi(ic).CevirAsync(metin, Tr, En);

        Assert.Contains("\n\n", sonuc.CevrilmisMetin);
    }

    // Progress<T> geri çağrıyı başka iş parçacığında çalıştırabilir; testte sıra bozulmasın diye aynı iş parçacığında çalışır.
    private class SenkronIlerleme : IProgress<(int bitti, int toplam)>
    {
        private readonly Action<(int bitti, int toplam)> _islem;
        public SenkronIlerleme(Action<(int bitti, int toplam)> islem) => _islem = islem;
        public void Report((int bitti, int toplam) deger) => _islem(deger);
    }
}
