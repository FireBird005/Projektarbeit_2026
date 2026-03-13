using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Benutzer
    {
        public int Benutzerid { get; set; }  
        public string Benutzername { get; set; } 
        public string Passworthash { get; set; } 
        public string Passwordnonhash { get; set; }
        public string NeuesPassword { get; set; }
        public bool Aktiv { get; set; } 
        public int? Personalnr { get; set; } 
    }
}