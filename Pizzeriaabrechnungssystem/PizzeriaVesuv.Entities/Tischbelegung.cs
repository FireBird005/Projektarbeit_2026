using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Tischbelegung
    {
        public int Belegungid { get; set; } 
        public DateTime Datum { get; set; }    
        public int Slot { get; set; }
        public int Personenanzahl { get; set; }
        public int Tischnr { get; set; } 
        public int Gastid { get; set; } 
        public int Personalnr { get; set; } 
        public int? Reservierungid { get; set; }
    }
}