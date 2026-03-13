using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.Models.Models_DataAcces;
using PizzeriaVesuv.BuisnesLogic.Validators;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class GastService
    {
        private readonly GastRepository _gastRepository;
        private readonly GastValidator _gastValidator;
        
        public GastService()
        {
            _gastRepository = new GastRepository();
            _gastValidator = new GastValidator();
        }
        
        // === Service Methoden ===
        //Suche Gast
        public List<Gast> SucheGast(string suchbegriff)
        {
            // VALIDIERUNG (Geschäftslogik!)
            if (string.IsNullOrWhiteSpace(suchbegriff))
                return _gastRepository.GetAll(); 
            
            if (suchbegriff.Length < 1)
                return new List<Gast>();  
            
            // TELEFONNUMMER-ERKENNUNG (neu)
            if (IsTelefonnummer(suchbegriff))
            {
                string safeTelefon = suchbegriff.Trim().Replace("'", "''");
                return _gastRepository.GetByTelefon(safeTelefon);
            }
            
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
                return _gastRepository.SearchByOneTerm(safeBegriffe[0]);
            }
            else if (begriffe.Length == 2)
            {
                // Zwei Begriffe: Vorname + Nachname
                return _gastRepository.SearchByTwoTerms(safeBegriffe[0], safeBegriffe[1]);
            }
            else
            {
                // Mehr als zwei Begriffe: Alle müssen vorkommen
                return _gastRepository.SearchByMultipleTerms(safeBegriffe);
            }
        }
        
        // Alle Gäste
        public List<Gast> GetAlleGaeste()
        {
            return _gastRepository.GetAll();
        }
        
        // Gast mit ID
        public Gast GetGastById(int gastId)
        {
            return _gastRepository.GettByid(gastId);
        }
        
        // Neuen Gast Anlegen
        public int AddGast(Gast gast)
        {
            _gastValidator.Validate(gast);
            return _gastRepository.Insert(gast);
        }
        
        // Gast Aktualisieren
        public void EditGast(Gast gast)
        {
            _gastValidator.Validate(gast);
            _gastRepository.Update(gast);
        }
        
        // Soft Delete User
        public void DeleteGast(int gastId)
        {
            _gastRepository.SetDeleted(gastId);
        }
        
        // Get Gast Vor + Nachname By ID
        public string GetVorAndNachnameById(int id)
        {
            Gast gast = _gastRepository.GettByid(id);
            string vorundnachname = gast.Vorname + " " + gast.Nachname;
            return  vorundnachname;
        }
        
        // === HILFSMETHODEN (Private) ===
        
        // Erkenne Telefonnummern 
        private bool IsTelefonnummer(string eingabe)
        {
            // Erkennt: 0511123456 / +49511123456 / 0511 123456 / 0511-123456
            return Regex.IsMatch(eingabe.Trim(), @"^[\+\d][\d\s\-\/\(\)]{0,}$");
        }
        



    }
}
