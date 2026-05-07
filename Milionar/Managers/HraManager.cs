using System;
using System.Collections.Generic;
using Milionar.Models;

namespace Milionar.Managers
{
    public class HraManager
    {
        public int Kolo { get; private set; } = 0;
        public int GarantovanaVyhra { get; private set; } = 0;
        public int AktualniVyhra { get; private set; } = 0;
        public int PosledniVyhra { get; private set; } = 0;

        public bool JeKonecHry => Kolo >= 15;

        private List<int> castky = new List<int>()
        {
            10000000,
            5000000,
            2500000,
            1250000,
            640000,
            320000,
            160000,
            80000,
            40000,
            20000,
            10000,
            5000,
            3000,
            2000,
            1000
        };

        public void DalsiKolo()
        {
            if (JeKonecHry)
                return;

            Kolo++;

            int index = Math.Max(0, castky.Count - Kolo);
            AktualniVyhra = castky[index];

            if (Kolo < 5)
                GarantovanaVyhra = 0;

            if (Kolo == 5)
                GarantovanaVyhra = 10000;

            if (Kolo == 10)
                GarantovanaVyhra = 320000;

            if (Kolo == 15)
                GarantovanaVyhra = 10000000;
        }

        public void SpravnaOdpoved()
        {
            PosledniVyhra = AktualniVyhra;
        }

        public int VyhraPriOdstoupeni()
        {
            return PosledniVyhra;
        }

        public int VyhraPriChybe()
        {
            return GarantovanaVyhra;
        }

        public Obtiznost DejObtiznost()
        {
            if (Kolo <= 5) return Obtiznost.Lehka;
            if (Kolo <= 10) return Obtiznost.Stredni;
            return Obtiznost.Tezka;
        }

        public bool JeVyhra()
        {
            return Kolo == 15;
        }
    }
}
