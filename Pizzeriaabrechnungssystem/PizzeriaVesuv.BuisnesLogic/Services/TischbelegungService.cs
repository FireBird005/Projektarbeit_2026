using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.Entities;
using System;
using PizzeriaVesuv.BuisnesLogic.Validators;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.Models;
using PizzeriaVesuv.Models.Models_BuisnesLogic;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class TischbelegungService
    {
        private readonly TischbelegungRepository _tischbelegungrepository;
        private readonly CheckInValidator        _CheckInvalidator;
       
        public TischbelegungService()
        {
            _tischbelegungrepository = new TischbelegungRepository();
            _CheckInvalidator = new CheckInValidator();
        }

        public void CheckIn(CheckInErgebnis ergebnis)
        {
            
            _CheckInvalidator.Validate(ergebnis);
            
            var belegung = new Tischbelegung
            {
                Tischnr = ergebnis.TischNr,
                Gastid = ergebnis.GastId,
                Personalnr = ergebnis.PersonalNr,
                Personenanzahl = ergebnis.Personenanzahl,
                Datum = ergebnis.Datum,
                Slot = ergebnis.Slot,
                Reservierungid = ergebnis.ReservierungId
            };

            _tischbelegungrepository.Insert(belegung);
        }
    }
}