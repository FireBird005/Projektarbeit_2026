using System;
using PizzeriaVesuv.Entities;

namespace PizzeriaVesuv.BuisnesLogic.Validators
{
    public class GastValidator
    {
        // Überprüft, ob alle pflichtfelder ausgefüllt sind  
        public void Validate(Gast gast)
        {
            if (string.IsNullOrWhiteSpace(gast.Vorname))
                throw new Exception("Vorname darf nicht leer sein.");

            if (string.IsNullOrWhiteSpace(gast.Nachname))
                throw new Exception("Nachname darf nicht leer sein.");

            if (string.IsNullOrWhiteSpace(gast.Telefon))
                throw new Exception("Telefonnummer darf nicht leer sein.");
        }
    }
}