using System;

namespace PizzeriaVesuv.Models.Models_BuisnesLogic
{
    public class CheckInEingabe
    {
        public int        TischNr        { get; set; }
        public int?       ReservierungId { get; set; } // null = Walk-in
        public int?       GastId         { get; set; }
        public string     GastName   { get; set; }
        public int?       Personenanzahl { get; set; }
        public DateTime   Datum          { get; set; }
        public int        Slot           { get; set; }  
    }
}