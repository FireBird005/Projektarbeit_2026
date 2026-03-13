using System;
using PizzeriaVesuv.Entities;

namespace PizzeriaVesuv.BuisnesLogic.Validators
{
    public class SpeiseValidator
    {
        public void Validate(Speise speise)
        {
            // BEZEICHNUNG 
            if (string.IsNullOrWhiteSpace(speise.Bezeichnung))
                throw new Exception("Bezeichnung darf nicht leer sein.");

            if (speise.Bezeichnung.Trim().Length < 2)
                throw new Exception("Bezeichnung muss mindestens 2 Zeichen lang sein.");

            if (speise.Bezeichnung.Length > 50)
                throw new Exception("Bezeichnung darf maximal 50 Zeichen lang sein.");

            // BESCHREIBUNG (optional, aber Längenbegrenzung) 
            if (speise.Beschreibung != null && speise.Beschreibung.Length > 500)
                throw new Exception("Beschreibung darf maximal 500 Zeichen lang sein.");

            // PREIS 
            if (speise.Preis <= 0)
                throw new Exception("Preis muss größer als 0,00 € sein.");

            if (speise.Preis > 999.99m)
                throw new Exception("Preis darf maximal 999,99 € betragen.");
        }
    }
}