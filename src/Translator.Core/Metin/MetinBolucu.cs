using System.Text;

namespace Translator.Core.Metin;

// Uzun metni API sınırına (UTF-8 bayt) sığacak parçalara böler; static yardımcı sınıf olduğu için nesne üretilmez.
// Sıra: önce cümle sonlarından, sığmazsa kelimelerden, o da olmazsa karakterlerden. Parçalar birleşince metin birebir aynıdır.
public static class MetinBolucu
{
    public static IReadOnlyList<string> Bol(string metin, int azamiBayt = 450)
    {
        // Bir karakter en fazla 4 bayt tuttuğu için bundan küçük sınır anlamsızdır.
        if (azamiBayt < 4)
            throw new ArgumentOutOfRangeException(nameof(azamiBayt), "En az 4 bayt olmalı.");

        var parcalar = new List<string>();
        if (string.IsNullOrEmpty(metin)) return parcalar;

        var anlik = new StringBuilder();   // şu an doldurulan parça
        int anlikBayt = 0;

        foreach (string kucuk in KucukParcalar(metin, azamiBayt))
        {
            int bayt = Encoding.UTF8.GetByteCount(kucuk);
            if (anlikBayt + bayt > azamiBayt)
            {
                parcalar.Add(anlik.ToString());
                anlik.Clear();
                anlikBayt = 0;
            }
            anlik.Append(kucuk);
            anlikBayt += bayt;
        }
        if (anlik.Length > 0) parcalar.Add(anlik.ToString());
        return parcalar;
    }

    // Metni, her biri sınıra sığan küçük parçalara ayırır (cümle -> kelime -> karakter).
    private static IEnumerable<string> KucukParcalar(string metin, int azamiBayt)
    {
        foreach (string cumle in CumleleriAyir(metin))
        {
            if (Bayt(cumle) <= azamiBayt)
            {
                yield return cumle;
                continue;
            }

            foreach (string kelime in KelimeleriAyir(cumle))
            {
                if (Bayt(kelime) <= azamiBayt)
                {
                    yield return kelime;
                    continue;
                }

                foreach (string karakterGrubu in KarakterleriAyir(kelime, azamiBayt))
                    yield return karakterGrubu;
            }
        }
    }

    // Cümle sonu: . ! ? … (arkasından boşluk/metin sonu gelirse; "3.14" bölünmesin) ya da satır sonu.
    // Cümlenin arkasındaki boşluklar cümleyle kalır, böylece hiçbir şey kaybolmaz.
    private static IEnumerable<string> CumleleriAyir(string metin)
    {
        var cumle = new StringBuilder();
        for (int i = 0; i < metin.Length; i++)
        {
            char c = metin[i];
            cumle.Append(c);

            if (c == '\n')
            {
                yield return cumle.ToString();
                cumle.Clear();
            }
            else if (c is '.' or '!' or '?' or '…' && (i + 1 == metin.Length || char.IsWhiteSpace(metin[i + 1])))
            {
                // Sonraki boşlukları da bu cümleye kat (satır sonuna gelince dur).
                while (i + 1 < metin.Length && char.IsWhiteSpace(metin[i + 1]) && metin[i] != '\n')
                {
                    i++;
                    cumle.Append(metin[i]);
                    if (metin[i] == '\n') break;
                }
                yield return cumle.ToString();
                cumle.Clear();
            }
        }
        if (cumle.Length > 0) yield return cumle.ToString();
    }

    // Her kelime, arkasındaki boşluklarla birlikte bir parça olur.
    private static IEnumerable<string> KelimeleriAyir(string cumle)
    {
        int i = 0;
        while (i < cumle.Length)
        {
            int baslangic = i;
            while (i < cumle.Length && !char.IsWhiteSpace(cumle[i])) i++;
            while (i < cumle.Length && char.IsWhiteSpace(cumle[i])) i++;
            yield return cumle.Substring(baslangic, i - baslangic);
        }
    }

    // Tek kelime bile sığmıyorsa karakter karakter doldurur; Rune kullanıldığı için çok baytlı karakter ortadan bölünmez.
    private static IEnumerable<string> KarakterleriAyir(string kelime, int azamiBayt)
    {
        var grup = new StringBuilder();
        int grupBayt = 0;
        foreach (Rune r in kelime.EnumerateRunes())
        {
            if (grupBayt + r.Utf8SequenceLength > azamiBayt)
            {
                yield return grup.ToString();
                grup.Clear();
                grupBayt = 0;
            }
            grup.Append(r.ToString());
            grupBayt += r.Utf8SequenceLength;
        }
        if (grup.Length > 0) yield return grup.ToString();
    }

    private static int Bayt(string s) => Encoding.UTF8.GetByteCount(s);
}
