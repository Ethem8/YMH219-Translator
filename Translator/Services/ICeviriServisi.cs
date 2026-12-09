using System.Threading;
using System.Threading.Tasks;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri yapan servislerin ortak sözleşmesi. Form sadece bu arayüzü bilir;
    /// MyMemory yerine başka bir API kullanmak için yeni bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface ICeviriServisi
    {
        /// <summary>Servisin adı (README ve durum çubuğunda gösterilir).</summary>
        string Ad { get; }

        /// <summary>Tek istekte çevrilebilecek en fazla karakter sayısı.</summary>
        int AzamiKarakter { get; }

        /// <summary>Metni asenkron olarak çevirir. Hata durumunda <see cref="CeviriHatasi"/> fırlatır.</summary>
        Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal);
    }
}
