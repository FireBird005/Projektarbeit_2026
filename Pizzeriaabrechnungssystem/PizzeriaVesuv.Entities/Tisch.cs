using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Tisch
    {
        public int Tischnr { get; set; }
        public int Plaetze { get; set; }
        public string Lage { get; set; }
        public bool Loeschkennzeichen { get; set; }
        
        public string Anzeige => $"Tisch {Tischnr} ({Lage}) – {Plaetze} Plätze";
    }
}
