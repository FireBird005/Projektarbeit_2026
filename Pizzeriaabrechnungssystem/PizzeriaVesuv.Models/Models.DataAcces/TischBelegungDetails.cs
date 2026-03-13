using System;

namespace PizzeriaVesuv.Models.Models_DataAcces
{
    public class TischBelegungDetails
    {
        
            // Aus TISCH
            public int TischNr { get; set; }
            public int Plaetze { get; set; }
            public string Lage { get; set; }
        
            // Aus TISCHBELEGUNG
            public int? BelegungID { get; set; }  // nullable, falls Tisch frei
            public DateTime? Datum { get; set; }
            public int? Slot { get; set; }
            public int? Personenanzahl { get; set; }
        
            // Aus GAST (JOIN)
            public int? GastID { get; set; }
            public string GastVorname { get; set; }
            public string GastNachname { get; set; }
            public string GastTelefon { get; set; }
        
            // Aus MITARBEITER (JOIN)
            public int? PersonalNr { get; set; }
            public string MitarbeiterVorname { get; set; }
            public string MitarbeiterNachname { get; set; }
            
            // Aus RESERVIERUNG (optional, da nullable FK)
            public string ReservierungStatus { get; set; }
        
            // Hilfseigenschaft für UI
            public string GastName => 
                string.IsNullOrEmpty(GastVorname) ? "Frei" : $"{GastVorname} {GastNachname}";
        
            public string MitarbeiterName => 
                string.IsNullOrEmpty(MitarbeiterVorname) ? "-" : $"{MitarbeiterVorname} {MitarbeiterNachname}";
            
            public string StatusAnzeige =>
                string.IsNullOrEmpty(ReservierungStatus) ? "Keine Reservierung" : ReservierungStatus;
        
        
    }
}