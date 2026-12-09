using System;

namespace Translator.Models
{
    /// <summary>Tamamlanmış bir çeviri: geçmiş listesinde ve dosyada saklanır.</summary>
    public class CeviriSonucu
    {
        public CeviriSonucu(string kaynakMetin, string cevrilmisMetin, Dil kaynakDil, Dil hedefDil)
        {
            KaynakMetin = kaynakMetin;
            CevrilmisMetin = cevrilmisMetin;
            KaynakDil = kaynakDil;
            HedefDil = hedefDil;
            Zaman = DateTime.Now;
        }

        public string KaynakMetin { get; }

        public string CevrilmisMetin { get; }

        public Dil KaynakDil { get; }

        public Dil HedefDil { get; }

        public DateTime Zaman { get; }

        /// <summary>Ör. "Türkçe → İngilizce"</summary>
        public string DilYonu
        {
            get { return KaynakDil.Ad + " → " + HedefDil.Ad; }
        }
    }
}
