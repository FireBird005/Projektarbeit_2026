using System;

namespace PizzeriaVesuv.Models.Models_BuisnesLogic
{
    public class CheckInErgebnis
    {
        public int      TischNr        { get; set; }
        public int      GastId         { get; set; }
        public int      PersonalNr     { get; set; }
        public int      Personenanzahl { get; set; }
        public DateTime Datum          { get; set; }
        public int      Slot           { get; set; }
        public int?     ReservierungId { get; set; }  
    }
}