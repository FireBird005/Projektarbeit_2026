using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.Entities
{
    public class Bestellposition
    {
        public int Bestellposid { get; set; }  
        public int Bestellungid { get; set; }  
        public int Speiseid { get; set; }  
        public int Menge { get; set; } 
        public decimal Einzelpreis { get; set; } 
    }
}
