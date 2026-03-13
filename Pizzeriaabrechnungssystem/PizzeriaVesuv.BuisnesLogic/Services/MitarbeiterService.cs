using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Validators;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class MitarbeiterService
    {
        private readonly MitarbeiterRepository _mitarbeiterrepository;
        private readonly BenutzerRepository _benutzerrepository;
        private readonly AuthService _authService;
        private readonly MitarbeiterValidator _mitarbeiterValidator;
        
        public MitarbeiterService()
        {
            _mitarbeiterrepository = new MitarbeiterRepository();
            _benutzerrepository = new BenutzerRepository();
            _authService = new AuthService();
            _mitarbeiterValidator = new MitarbeiterValidator();
        }
        
        // === Service Methoden ===
        //Suche Gast
        public List<Mitarbeiter> SucheMitarbeiter(string suchbegriff)
        {
            // VALIDIERUNG (Geschäftslogik!)
            if (string.IsNullOrWhiteSpace(suchbegriff))
                return _mitarbeiterrepository.GetALL(); 
            
            if (suchbegriff.Length < 1)
                return new List<Mitarbeiter>();  
            
            // STRING-VERARBEITUNG
            string[] begriffe = suchbegriff.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            // SQL-Injection-Schutz 
            List<string> safeBegriffe = begriffe
                .Select(b => b.Trim().Replace("'", "''"))
                .ToList();
            
            // ENTSCHEIDUNG welche Repository-Methode 
            if (begriffe.Length == 1)
            {
                // Ein Begriff: Einfache Suche
                return _mitarbeiterrepository.SearchByOneTearm(safeBegriffe[0]);
            }
            else if (begriffe.Length == 2)
            {
                // Zwei Begriffe: Vorname + Nachname
                return _mitarbeiterrepository.SearchByTwoTearm(safeBegriffe[0], safeBegriffe[1]);
            }
            else
            {
                // Mehr als zwei Begriffe: Alle müssen vorkommen
                return _mitarbeiterrepository.SearchByMultipleTerms(safeBegriffe);
                
            }
        }
        
        //Mitarbeiter durch ID Laden
        public Mitarbeiter GetMitarbeiterById(int id)
        {
            return _mitarbeiterrepository.GetMitarbeiterByID(id);
        }
        
        // Benutzer durch Personalnr Laden
        public Benutzer GetMitarbeiterByPersonalNr(int personalnr)
        {
            return _benutzerrepository.GetBenutzerByPersonalNr(personalnr);
        }
        
        //Alle Mitarbeiter Laden
        public List<Mitarbeiter> GetAllMitarbeiter()
        {
            return _mitarbeiterrepository.GetALL();
        }
        
       // Neuen Mitarbeiter Anlegen
       public int AddMitarbeiter(MitarbeiterAnlegen mitarbeiterAnlegen)
       {
           _mitarbeiterValidator.Validate(mitarbeiterAnlegen);
           _mitarbeiterValidator.ValidatePasswort(mitarbeiterAnlegen);
           int mitarbeiterid = _mitarbeiterrepository.Insert(new Mitarbeiter
           {
               Vorname = mitarbeiterAnlegen.Vorname,
               Nachname = mitarbeiterAnlegen.Nachname,
               Bereich = mitarbeiterAnlegen.Bereich
           });
           _benutzerrepository.Insert(new Benutzer
           {
               Benutzername =  mitarbeiterAnlegen.Benutzername,
               Passworthash = _authService.HashPasswort(mitarbeiterAnlegen.Passwort),
               Personalnr = mitarbeiterid 
           });
           return mitarbeiterid;
       }
       
       // Mitarbeiter Aktualisieren
       public void UpdateMitarbeiter(MitarbeiterAnlegen mitarbeiterAnlegen)
       {
           _mitarbeiterValidator.Validate(mitarbeiterAnlegen);
           _mitarbeiterrepository.Update(new Mitarbeiter
           {
               Personalnr = mitarbeiterAnlegen.Personalnr,
               Vorname = mitarbeiterAnlegen.Vorname,
               Nachname = mitarbeiterAnlegen.Nachname,
               Bereich = mitarbeiterAnlegen.Bereich
           });
           
           _benutzerrepository.Update(new Benutzer
           {
               Benutzername =   mitarbeiterAnlegen.Benutzername,
           });
       }
       
       // Aktualisiere Password
       public void UpdatePassword(Benutzer benutzer)
       { 
           _authService.Login(benutzer);
           
           _benutzerrepository.UpdatePassword(new Benutzer
           {
               Benutzerid =  benutzer.Benutzerid,
               Passworthash =  _authService.HashPasswort(benutzer.NeuesPassword), 
           });
   
       }
       
       // Mitarbeiter Löschen
       public void DeleteMitarbeiter(int id)
       {
           _mitarbeiterrepository.SetDeleted(id);
           _benutzerrepository.SetAktivFalse(id);
       }
        
    }
}
