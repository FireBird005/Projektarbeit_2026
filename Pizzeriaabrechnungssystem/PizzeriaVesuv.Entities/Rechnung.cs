using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Rechnung
    {
        public int Rechnungid { get; set; }
        public DateTime Rechnungsdatum { get; set; }
        public decimal Gesamtbetrag { get; set; }
        public int Belegungid { get; set; }
    }
}