using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.DataAcces;
using PizzeriaVesuv.DataAcces.Repositories;

namespace PizzeriaVesuv.BuisnesLogic.Validators
{
    class ReservierungValidator
    {
        private readonly ReservierungRepository _reservierungRepo;

        public ReservierungValidator()
        {
            _reservierungRepo = new ReservierungRepository();
        }
        public void Validate(Reservierung reservierung)
        {
            if (!_reservierungRepo.IsTischVerfuegbar(
                    reservierung.TischNr, 
                    reservierung.Datum, 
                    reservierung.Slot, 
                    reservierung.Reservierungsid))
            {
                throw new Exception(
                    $"Tisch {reservierung.TischNr} ist am {reservierung.Datum:dd.MM.yyyy} " +
                    $"in diesem Slot bereits belegt.");
            }
        }
    }
}
