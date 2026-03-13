namespace PizzeriaVesuv.Models.Models_BuisnesLogic
{
    public class MitarbeiterAnlegen
    {
        // Mitarbeiter-Daten
        public int Personalnr { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Bereich { get; set; }

        // Benutzer-Daten
        public int Benutzerid  { get; set; }
        public string Benutzername { get; set; }
        public string Passwort { get; set; }
        public bool Aktiv { get; set; }
    }
}