using System;

namespace PizzeriaVesuv.Models.Models.DataAcces
{
    public class KuechenansichtPosition
    {
        public int     BestellposId       { get; set; }
        public int     Menge              { get; set; }
        public decimal Einzelpreis        { get; set; }
        public string  SpeisenBezeichnung { get; set; }
        public string  Kategorie          { get; set; }
        public DateTime Bestellzeitpunkt  { get; set; }
        public int     BestellungsId      { get; set; }
        public int     TischNr            { get; set; }
        public string  Lage               { get; set; } 
    }
}