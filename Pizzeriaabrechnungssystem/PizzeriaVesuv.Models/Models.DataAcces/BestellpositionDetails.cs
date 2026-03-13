using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Models.Models.DataAcces
{
    public class BestellpositionDetails
    {
        // Aus bestellposition
        public int BestellposId { get; set; }
        public int Menge { get; set; }
        public decimal Einzelpreis { get; set; }
        public decimal Gesamtpreis { get; set; }  // berechnet: menge * einzelpreis

        // Aus speise (JOIN)
        public string Bezeichnung { get; set; }
        public string Kategorie { get; set; }
    }
}
