using System;
using PizzeriaVesuv.Models.Models_BuisnesLogic;
using PizzeriaVesuv.Entities;

namespace PizzeriaVesuv.BuisnesLogic.Validators
{
    public class MitarbeiterValidator
    {
        // Validiere Daten (Kein Passwort)
        public void Validate(MitarbeiterAnlegen mitarbeiter)
        {
            // Mitarbeiter-Daten
            if (string.IsNullOrWhiteSpace(mitarbeiter.Vorname))
                throw new Exception("Vorname darf nicht leer sein.");

            if (string.IsNullOrWhiteSpace(mitarbeiter.Nachname))
                throw new Exception("Nachname darf nicht leer sein.");

            if (string.IsNullOrWhiteSpace(mitarbeiter.Bereich))
                throw new Exception("Bereich darf nicht leer sein.");

            // Benutzer-Daten
            if (string.IsNullOrWhiteSpace(mitarbeiter.Benutzername))
                throw new Exception("Benutzername darf nicht leer sein.");
        }

        // Validiere Passwort
        public void ValidatePasswort(MitarbeiterAnlegen mitarbeiter)
        {
            if (string.IsNullOrWhiteSpace(mitarbeiter.Passwort))
                throw new Exception("Passwort darf nicht leer sein.");

            if (mitarbeiter.Passwort.Length < 8)
                throw new Exception("Passwort muss mindestens 8 Zeichen lang sein."); 
        }
    }
}