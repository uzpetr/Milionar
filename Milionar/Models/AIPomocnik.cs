using System;
using System.Drawing;

namespace Milionar.Models
{
    public class AIPomocnik
    {
        public string Jmeno { get; }
        public double IQ { get; }
        public string Styl { get; }
        public Color BarvaChatu { get; }

        private static Random rnd = new Random();

        public AIPomocnik(string jmeno, double iq, string styl, Color barva)
        {
            Jmeno = jmeno;
            IQ = iq;
            Styl = styl;
            BarvaChatu = barva;
        }

        public string VytvorOdpoved(string otazka, string[] moznosti, int spravnyIndex, int obtiznost)  
        {
            double sance = IQ - (obtiznost * 0.05);
            bool jeSpravne = rnd.NextDouble() < sance;

            int finalniVyber = jeSpravne ? spravnyIndex : rnd.Next(0, 4);
            string pismeno = ((char)('A' + finalniVyber)).ToString();
            string text = moznosti[finalniVyber];

            return FormatujZpravu(otazka, pismeno, text, finalniVyber == spravnyIndex);
        }

        private string FormatujZpravu(string otazka, string pismeno, string text, bool spravne)
        {
            switch (Styl)
            {
                case "Upovídaný":
                    return $"Díval jsem se na otázku '{otazka}' a vypadá to, že správná odpověď je {pismeno}) {text}. Doufám, že se nepletu!";
                case "Stručný":
                    return $"Odpověď je {pismeno}.";
                case "Technický":
                    return $"Na základě mých tréninkových dat s 89% pravděpodobností doporučuji {pismeno} ({text}).";
                case "Zdvořilý":
                    return $"Rád vám pomohu. Po důkladné analýze se domnívám, že správnou volbou je varianta {pismeno}.";
                case "Sarkastický":
                    return spravne ? $"To je přece jasné - {pismeno}. To by zvládl každý." : $"Nejsem si jistý, ale zkus {pismeno}, ať už to máme za sebou.";
                default:
                    return $"Zvolil bych {pismeno}.";
            }
        }
    }
}
