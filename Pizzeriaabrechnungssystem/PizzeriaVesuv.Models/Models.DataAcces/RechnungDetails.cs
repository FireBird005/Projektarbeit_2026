using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Models.Models.DataAcces
{
    public class RechnungDetails
    {
        // Aus rechnung
        public int RechnungId { get; set; }
        public DateTime Rechnungsdatum { get; set; }
        public decimal Gesamtbetrag { get; set; }

        // Aus tischbelegung
        public int Slot { get; set; }

        // Aus gast (JOIN)
        public int GastId { get; set; }
        public string GastName { get; set; }

        // Aus tisch (JOIN)
        public int TischNr { get; set; }

        // Aus mitarbeiter (JOIN)
        public string Mitarbeiter { get; set; }
    }
}
