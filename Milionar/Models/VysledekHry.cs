using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milionar.Models
{
    public class VysledekHry
    {
        public string JmenoHrace { get; set; }
        public int Castka { get; set; }
        public DateTime DatumCas { get; set; }

        public VysledekHry() { }

        public VysledekHry(string jmenoHrace, int castka)
        {
            JmenoHrace = jmenoHrace;
            Castka = castka;
            DatumCas = DateTime.Now;
        }
    }
}
