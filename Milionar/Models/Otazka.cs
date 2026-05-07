using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milionar.Models
{
    public abstract class Otazka
    {
        public string Text { get; set; }
        public string[] Odpovedi { get; set; }
    }
}
