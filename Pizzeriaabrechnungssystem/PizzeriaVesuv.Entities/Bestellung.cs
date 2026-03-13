using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Bestellung
    {
        public int Bestellungid { get; set; } 
        public DateTime Zeitpunkt { get; set; }     
        public int Belegungid { get; set; }  
        public int Personalnr { get; set; }  
    }
}
