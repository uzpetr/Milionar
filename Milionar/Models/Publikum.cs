using System;
using System.Collections.Generic;
using System.Linq;

namespace Milionar.Models
{
    public class Publikum
    {
        private static Random rnd = new Random();

        public int[] Vypocitej(VyberOtazka otazka, List<int> aktivniOdpovedi)
        {
            int[] procenta = new int[4];

            int min, max;

            switch (otazka.Obtiznost)
            {
                case Obtiznost.Lehka:
                    min = 70; max = 90;
                    break;
                case Obtiznost.Stredni:
                    min = 50; max = 70;
                    break;
                default:
                    min = 30; max = 50;
                    break;
            }

            bool chyba = rnd.Next(0, 100) < 15;

            int indexSpravne = otazka.SpravnyIndex;

            if (chyba)
            {
                var spatne = aktivniOdpovedi.Where(i => i != indexSpravne).ToList();
                if (spatne.Count > 0)
                    indexSpravne = spatne[rnd.Next(spatne.Count)];
            }

            int hlavni = rnd.Next(min, max + 1);
            procenta[indexSpravne] = hlavni;

            int zbyva = 100 - hlavni;

            var ostatni = aktivniOdpovedi.Where(i => i != indexSpravne).ToList();

            int minimalniSoucet = ostatni.Count;
            zbyva -= minimalniSoucet;

            for (int j = 0; j < ostatni.Count; j++)
            {
                int i = ostatni[j];

                if (j == ostatni.Count - 1)
                {
                    procenta[i] = zbyva + 1; 
                }
                else
                {
                    int nahodne = rnd.Next(0, zbyva + 1);
                    procenta[i] = nahodne + 1; 
                    zbyva -= nahodne;
                }
            }

            return procenta;
        }
    }
}
