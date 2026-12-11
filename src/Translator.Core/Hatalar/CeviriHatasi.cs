namespace Translator.Core.Hatalar;

// Çeviri hatası; Message kullanıcıya gösterilecek Türkçe metindir, Tur ise hata çeşididir.
public class CeviriHatasi : Exception
{
    public HataTuru Tur { get; }

    public CeviriHatasi(HataTuru tur, string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
        Tur = tur;
    }
}
