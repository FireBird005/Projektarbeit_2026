using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Mitarbeiter
    {
        public int Personalnr { get; set; }
        public string Vorname  { get; set; }
        public  string Nachname  { get; set; }
        public string Bereich  { get; set; }
        public bool Loeschkennzeichen { get; set; }
        
        public string FullName => $"{Vorname} {Nachname}";
    }
}
