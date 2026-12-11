using Translator.Core.Modeller;

namespace Translator.Core.Servisler;

// Her çeviri servisinin (API) uyması gereken sözleşme.
public interface ICeviriServisi
{
    string Ad { get; }

    Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default);
}
