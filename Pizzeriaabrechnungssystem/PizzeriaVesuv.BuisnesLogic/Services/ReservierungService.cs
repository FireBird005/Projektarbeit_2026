using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.DataAcces;
using PizzeriaVesuv.Models.Models_DataAcces;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic.Validators;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class ReservierungService
    {
        private readonly ReservierungRepository _reservierungsrepository;
        private readonly ReservierungValidator _reservierungValidator;
        private readonly TischbelegungRepository _tischbelegungsrepository;
        
        public ReservierungService()
        {
            _reservierungsrepository = new ReservierungRepository();
            _reservierungValidator = new ReservierungValidator();
            _tischbelegungsrepository = new TischbelegungRepository();
        }
        
        // === Service Methoden ===
        
        // Reservierung mit ID Laden
        public Reservierung GetReservierungById(int reservierungId)
        {
            return _reservierungsrepository.GetById(reservierungId);
        }
        
        // Alle Reservirungen Laden
        public List<Reservierung> GetAllReservierungs()
        {
            return _reservierungsrepository.GetAll();
        }
        
        // Offene Reservierungen Laden
        public List<Reservierung> GetOffeneReservierung()
        {
            return _reservierungsrepository.GetOffene();
        }
        
        // Bestätigte Resservirungen Laden
        public List<Reservierung> GetBestätigteReservierung()
        {
            return _reservierungsrepository.GetBestätigte();
        }
        
        // Stonirte Resservirungen Laden
        public List<Reservierung> GetStonierteReservierung()
        {
            return _reservierungsrepository.GetStonierte();
        }
        
        // Neue Reservierung anlegen
        public int InsertReservierung(Reservierung reservierung)
        {
            _reservierungValidator.Validate(reservierung);
            reservierung.Status = "Offen";
            return _reservierungsrepository.Insert(reservierung);
        }
        
        // Reservierung aktualisieren
        public void UpdateReservierung(Reservierung reservierung)
        {
            _reservierungValidator.Validate(reservierung);
            _reservierungsrepository.Update(reservierung);
        }
        
        // Reservierungsstatus offen
        public void StatusoffeneReservierung(int reservierungId)
        {
            _reservierungsrepository.Statusoffen(reservierungId);
        }
        
        // Reservirungsstatus bestätigt
        public void StatusbetsätigtReservierung(int reservierungId)
        {
            _reservierungsrepository.Statusbestätigt(reservierungId);
        }
        
        // Reservirungsstatus Stoniert
        public void StatusstonierteReservierung(int reservierungId)
        {
            _reservierungsrepository.Statusstorniert(reservierungId);
        }
        
        // Reservirung nach datum laden 
        public List<Reservierung> GetReservierungByDate(DateTime date)
        {
            return _reservierungsrepository.GetBydate(date);
        }
        
        // Reservierung nach aktuellem Datum Laden
        public List<Reservierung> GetReservierungByCurrentDate()
        {
            return GetReservierungByDate(DateTime.Today);
        }


    }
}
