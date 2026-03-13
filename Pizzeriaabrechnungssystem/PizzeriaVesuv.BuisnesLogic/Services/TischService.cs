using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.DataAcces;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.Models.Models_DataAcces;
using PizzeriaVesuv.BuisnesLogic.Validators;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class TischService
    {
        private readonly TischRepository _tischrepository;
        private readonly SlotService _slotService;
        private readonly TischValidator _tischvalidator;
        private readonly TischbelegungRepository _tischbelegungRepository;

        public TischService()
        {
            _tischrepository = new TischRepository();
            _slotService = SlotService.Instance;
            _tischvalidator = new TischValidator();
            _tischbelegungRepository = new TischbelegungRepository();
        }

        
        // === Haubtmethoden ===
        
        // Alle Tische
        public List<Tisch> GetAlleTische()
        {
            return _tischrepository.GetAll();
        }
        
        // Tisch mit ID
        public Tisch GetTischByID(int id)
        {
            return _tischrepository.GetByID(id);
        }
        
        // Neuen Tisch Anlegen
        public int AddTisch(Tisch tisch)
        {
            _tischvalidator.Validate(tisch);
            return _tischrepository.Insert(tisch);
        }
        
        // Tisch Aktualisieren
        public void EditTisch(Tisch tisch)
        {
            _tischvalidator.Validate(tisch);
            _tischrepository.Update(tisch);
        }
        
        // Soft Delete
        public void SoftDeleteTisch(int id)
        {
          _tischrepository.SetDelete(id);   
        }
        
        // Tisch Wiederherstellen
        public void RestoreTisch(int id)
        {
            _tischrepository.Restore(id);
        }
        
        // Freien Tisch 
        public List<Tisch> GetFreieTische(int personenanzahl, DateTime datum, int slot)
        {
            var alleTische = GetGeeigneteTische(personenanzahl);
            return alleTische
                .Where(t => !_tischbelegungRepository. CheckBelegung(datum, slot, t.Tischnr))
                .ToList();
        }

        
        // Geeignete Tische hinzufügen 
        public List<Tisch> GetGeeigneteTische(int personenanzahl)
        {
            if (personenanzahl <= 0)
                throw new Exception("Personenanzahl muss mindestens 1 sein.");

            return _tischrepository.GetTischeMitMinPlaetze(personenanzahl);
        }
        
        //Tischdetails mit Tischid zum aktuellem Zeitpunkt
       public TischBelegungDetails GetTischDetailsByid(int tischId)
        {
            return _tischrepository.GetDetailsById(tischId, _slotService.GetCurrentDate(), _slotService.GetSlotInt());
        }

       //Tischdetails zum aktuellem Zeitpunkt
        public List<TischBelegungDetails> GetTischBelegungDetails()
        {
           return _tischrepository.GetTischeMitBelegung(_slotService.GetCurrentDate(), _slotService.GetSlotInt()); 
        }
        
        
        
    }
}
