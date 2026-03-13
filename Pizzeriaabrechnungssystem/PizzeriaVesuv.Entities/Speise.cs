using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Speise
    {
        public int Speiseid { get; set; }
        public string Bezeichnung { get; set; }
        public string Beschreibung  { get; set; }
        public string Kategorie { get; set; }
        public decimal Preis  { get; set; }
        public bool Loeschkennzeichen  { get; set; }
    }
}
