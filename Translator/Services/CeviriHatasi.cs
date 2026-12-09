using System;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri sırasında oluşan ve kullanıcıya doğrudan gösterilebilecek hata.
    /// Ağ, zaman aşımı, kota ve geçersiz girdi gibi durumlar bu tipe çevrilir.
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj)
        {
        }

        public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
