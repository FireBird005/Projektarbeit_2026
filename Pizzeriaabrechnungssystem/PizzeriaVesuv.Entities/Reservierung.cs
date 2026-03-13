using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Reservierung
    {
        public int Reservierungsid { get; set; }
        public DateTime Datum { get; set; }
        public int Slot { get; set; }
        public int Personenanzahl { get; set; }
        public string Status { get; set; }
        public int Gastid { get; set; }
        public int TischNr { get; set; }
    }
}
