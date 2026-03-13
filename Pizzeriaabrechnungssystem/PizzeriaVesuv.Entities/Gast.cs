using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Gast
    {
        public int Gastid{ get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Telefon { get; set; }
        public bool Loeschkenzeichen  { get; set; }
    }
}
