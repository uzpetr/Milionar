using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milionar.Models
{
    public class VyberOtazka : Otazka
    {
        public int SpravnyIndex { get; set; }
        public Obtiznost Obtiznost { get; set; }
    }
}
