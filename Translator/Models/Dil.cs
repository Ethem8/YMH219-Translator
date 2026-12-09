using System.Collections.Generic;

namespace Translator.Models
{
    /// <summary>Çeviride kullanılabilen bir dil: API'nin beklediği kod ve ekranda görünen ad.</summary>
    public class Dil
    {
        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        /// <summary>ISO dil kodu, ör. "tr", "en", "zh-CN".</summary>
        public string Kod { get; }

        public string Ad { get; }

        /// <summary>ComboBox'ta görünen metin.</summary>
        public override string ToString()
        {
            return Ad;
        }

        /// <summary>Hazır dil listesi (menüden kolay seçim için).</summary>
        public static IReadOnlyList<Dil> Liste { get; } = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("ja", "Japonca"),
            new Dil("zh-CN", "Çince")
        };
    }
}
