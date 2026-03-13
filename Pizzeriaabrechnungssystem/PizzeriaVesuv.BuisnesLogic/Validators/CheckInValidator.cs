using System;
using PizzeriaVesuv.Models.Models_BuisnesLogic;

namespace PizzeriaVesuv.BuisnesLogic.Validators
{
    public class CheckInValidator
    {
        public void Validate(CheckInErgebnis ergebnis)
        {
            if (ergebnis.GastId <= 0)
                throw new Exception("Bitte einen Gast auswählen.");

            if (ergebnis.PersonalNr <= 0)
                throw new Exception("Bitte einen Mitarbeiter auswählen.");

            if (ergebnis.Personenanzahl <= 0)
                throw new Exception("Personenanzahl muss mindestens 1 sein.");

            if (ergebnis.Slot < 1 || ergebnis.Slot > 4)
                throw new Exception("Ungültiger Slot.");
        } 
    }
}