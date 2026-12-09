using System.Collections.Generic;
using System.IO;
using System.Text;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>Yapılan çevirileri bellekte tutar ve metin dosyasına kaydeder.</summary>
    public class CeviriGecmisi
    {
        private readonly List<CeviriSonucu> _kayitlar = new List<CeviriSonucu>();

        /// <summary>Dışarıya salt okunur verilir; ekleme sadece <see cref="Ekle"/> ile yapılır.</summary>
        public IReadOnlyList<CeviriSonucu> Kayitlar
        {
            get { return _kayitlar; }
        }

        public int Sayi
        {
            get { return _kayitlar.Count; }
        }

        public void Ekle(CeviriSonucu sonuc)
        {
            _kayitlar.Add(sonuc);
        }

        public void Temizle()
        {
            _kayitlar.Clear();
        }

        /// <summary>Geçmişi okunabilir bir .txt dosyasına (UTF-8) yazar.</summary>
        public void DosyayaKaydet(string dosyaYolu)
        {
            var metin = new StringBuilder();
            metin.AppendLine("YMH219 Translator - Çeviri Geçmişi");
            metin.AppendLine(new string('=', 40));

            foreach (CeviriSonucu kayit in _kayitlar)
            {
                metin.AppendLine();
                metin.AppendLine("[" + kayit.Zaman.ToString("dd.MM.yyyy HH:mm:ss") + "]  " + kayit.DilYonu);
                metin.AppendLine("Kaynak: " + kayit.KaynakMetin);
                metin.AppendLine("Çeviri: " + kayit.CevrilmisMetin);
            }

            File.WriteAllText(dosyaYolu, metin.ToString(), Encoding.UTF8);
        }
    }
}
