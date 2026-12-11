using System.Text;
using Translator.Core.Hatalar;
using Translator.Core.Metin;
using Translator.Core.Modeller;

namespace Translator.Core.Servisler;

// Decorator fikri: başka bir ICeviriServisi'ni sarar, uzun metni parçalara bölüp sırayla çevirir ve sonuçları birleştirir.
// Dışarıdan bakınca yine ICeviriServisi olduğu için (çok biçimlilik) arayüz kodu hiç değişmez.
public class ParcaliCeviriServisi : ICeviriServisi
{
    private readonly ICeviriServisi _ic;

    public string Ad => _ic.Ad;

    public ParcaliCeviriServisi(ICeviriServisi ic)
    {
        _ic = ic;
    }

    // Arayüzün metodu: ilerleme bildirimi olmadan çalışır.
    public Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
        => CevirAsync(metin, kaynak, hedef, null, iptal);

    // İlerleme isteyen arayüz (progress bar) bu overload'u çağırır: (biten parça, toplam parça).
    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef,
        IProgress<(int bitti, int toplam)>? ilerleme, CancellationToken iptal = default)
    {
        // Boş metinde hata kararını iç servise bırak.
        if (string.IsNullOrWhiteSpace(metin))
            return await _ic.CevirAsync(metin, kaynak, hedef, iptal);

        IReadOnlyList<string> parcalar = MetinBolucu.Bol(metin);

        // Tek parçaysa olduğu gibi ilet.
        if (parcalar.Count == 1)
        {
            CeviriSonucu tek = await _ic.CevirAsync(metin, kaynak, hedef, iptal);
            ilerleme?.Report((1, 1));
            return tek;
        }

        var birlesik = new StringBuilder();
        var saglayicilar = new List<string>();
        var eslesmeler = new List<double>();
        Dil aktifKaynak = kaynak;
        Dil? algilanan = null;

        for (int i = 0; i < parcalar.Count; i++)
        {
            if (iptal.IsCancellationRequested)
                throw new CeviriHatasi(HataTuru.Iptal, "Çeviri iptal edildi.");

            string parca = parcalar[i];
            string temiz = parca.Trim();
            // Parçanın baş ve sonundaki boşluklar/satır sonları çeviriye gönderilmez ama sonuca aynen geri konur.
            string bas = parca.Substring(0, parca.Length - parca.TrimStart().Length);
            string son = parca.Substring(parca.TrimEnd().Length);

            bool zatenHedefDilde = algilanan != null && algilanan.Kod == hedef.Kod;
            if (temiz.Length == 0 || zatenHedefDilde)
            {
                birlesik.Append(parca);   // çevrilecek bir şey yok
            }
            else
            {
                // Sıralı çağrı: MyMemory'yi yormamak için parçalar paralel gönderilmez.
                CeviriSonucu sonuc = await _ic.CevirAsync(temiz, aktifKaynak, hedef, iptal);
                birlesik.Append(bas).Append(sonuc.CevrilmisMetin).Append(son);

                if (!saglayicilar.Contains(sonuc.Saglayici)) saglayicilar.Add(sonuc.Saglayici);
                if (sonuc.EslesmeOrani is double oran) eslesmeler.Add(oran);

                // İlk algılanan dil sonraki parçalara kaynak olur; her parça başka dil bulmasın.
                if (algilanan == null && kaynak == Dil.Otomatik && sonuc.AlgilananDil != null)
                {
                    algilanan = sonuc.AlgilananDil;
                    aktifKaynak = algilanan;
                }
            }

            ilerleme?.Report((i + 1, parcalar.Count));
        }

        double? ortalama = eslesmeler.Count > 0 ? eslesmeler.Average() : null;
        // Parça başına alternatifler birleşik metne uymadığı için boş bırakılır.
        return new CeviriSonucu(metin, birlesik.ToString(), kaynak, hedef,
            string.Join(", ", saglayicilar), ortalama, new List<string>(), algilanan);
    }
}
