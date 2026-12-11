using System.Text;
using Translator.Core.Metin;

namespace Translator.Tests;

// MetinBolucu testleri: sınır, birleşince aynı metin, çok baytlı karakterler.
public class MetinBolucuTests
{
    private static int Bayt(string s) => Encoding.UTF8.GetByteCount(s);

    [Fact]
    public void Kisa_Metin_Tek_Parca_Olur()
    {
        var parcalar = MetinBolucu.Bol("Merhaba dünya.");

        Assert.Single(parcalar);
        Assert.Equal("Merhaba dünya.", parcalar[0]);
    }

    [Fact]
    public void Uzun_Metin_Sinira_Uyar_Ve_Birlesince_Aynidir()
    {
        string metin = string.Concat(Enumerable.Range(1, 80).Select(i => $"Bu {i}. cümledir! Değil mi? Evet…\nYeni satır. "));

        var parcalar = MetinBolucu.Bol(metin);

        Assert.True(parcalar.Count > 1);
        Assert.All(parcalar, p => Assert.True(Bayt(p) <= 450));
        Assert.Equal(metin, string.Concat(parcalar));
    }

    [Fact]
    public void Turkce_Cok_Baytli_Karakterler_Bozulmaz()
    {
        // Noktasız tek uzun kelime: karakter sınırından bölünmek zorunda kalır.
        string metin = new string('ğ', 700) + " şüçöı İ";

        var parcalar = MetinBolucu.Bol(metin, 100);

        Assert.All(parcalar, p => Assert.True(Bayt(p) <= 100));
        Assert.Equal(metin, string.Concat(parcalar));
        Assert.DoesNotContain(parcalar, p => p.Contains('�'));
    }

    [Fact]
    public void Bosluksuz_Cok_Uzun_Kelime_Bolunur()
    {
        string metin = new string('a', 1200);

        var parcalar = MetinBolucu.Bol(metin);

        Assert.Equal(3, parcalar.Count);   // 450 + 450 + 300
        Assert.Equal(metin, string.Concat(parcalar));
    }

    [Fact]
    public void Emoji_Gibi_Vekil_Cift_Karakterler_Ortadan_Bolunmez()
    {
        string metin = string.Concat(Enumerable.Repeat("😀", 50));   // her biri 4 bayt

        var parcalar = MetinBolucu.Bol(metin, 10);   // parça başına en fazla 2 emoji

        Assert.All(parcalar, p => Assert.True(Bayt(p) <= 10));
        Assert.Equal(metin, string.Concat(parcalar));
    }

    [Fact]
    public void Ondalik_Sayi_Cumle_Sonu_Sayilmaz()
    {
        string metin = "Pi sayısı 3.14 değeridir. " + new string('x', 440) + " son.";

        var parcalar = MetinBolucu.Bol(metin);

        Assert.DoesNotContain(parcalar, p => p.EndsWith("3."));
        Assert.Equal(metin, string.Concat(parcalar));
    }
}
