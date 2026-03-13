using System;

namespace PizzeriaVesuv.Models.Models_DataAcces
{
    public class BestellungDetails
    {
        public int BestellungId    { get; set; }
        public DateTime Zeitpunkt  { get; set; }
        public string Speisename   { get; set; }
        public int Menge           { get; set; }
        public decimal Einzelpreis { get; set; }
        public decimal Gesamtpreis => Menge * Einzelpreis; // berechnete Property
    }
    
}