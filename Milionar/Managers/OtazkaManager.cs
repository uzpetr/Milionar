using System.Collections.Generic;
using System.Linq;
using Milionar.Models;

namespace Milionar.Managers
{
    public class OtazkaManager
    {
        private List<VyberOtazka> lehke;
        private List<VyberOtazka> stredni;
        private List<VyberOtazka> tezke;

        private int iL = 0;
        private int iS = 0;
        private int iT = 0;

        public OtazkaManager(List<VyberOtazka> vsechnyOtazky)
        {
            lehke = vsechnyOtazky
               .Where(o => o.Obtiznost == Obtiznost.Lehka)
               .ToList();

            stredni = vsechnyOtazky
                .Where(o => o.Obtiznost == Obtiznost.Stredni)
                .ToList();

            tezke = vsechnyOtazky
                .Where(o => o.Obtiznost == Obtiznost.Tezka)
                .ToList();
        }


        public VyberOtazka Dalsi(Obtiznost obtiznost)
        {
            if (obtiznost == Obtiznost.Lehka)
            {
                if (iL >= lehke.Count) return null;
                return lehke[iL++];
            }
            if (obtiznost == Obtiznost.Stredni)
            {
                if (iL >= stredni.Count) return null;
                return stredni[iS++];
            }

            if (iT >= tezke.Count) return null;
            return tezke[iT++];
        }
    }
}
