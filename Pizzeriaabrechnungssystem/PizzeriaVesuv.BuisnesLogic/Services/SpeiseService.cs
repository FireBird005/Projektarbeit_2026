using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.BuisnesLogic.Validators;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class SpeiseService
    {
     private readonly SpeiseRepository _speiseRepository;
     private readonly SpeiseValidator _speiseValidator;

     public SpeiseService()
     {
         _speiseRepository = new SpeiseRepository();
         _speiseValidator = new SpeiseValidator();
     }
     
     // === Service Methoden ===
     
     // Suche Speise
     public List<Speise> SucheSpeise(string suchbegriff)
     {
         // VALIDIERUNG
         if (string.IsNullOrWhiteSpace(suchbegriff))
             return _speiseRepository.GetAll();

         // PREIS-ERKENNUNG (analog zur Telefonnummer-Erkennung bei Gast)
         if (IsPreis(suchbegriff, out decimal preis))
         {
             return _speiseRepository.GetByPreis(preis);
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
             // Ein Begriff: Suche in Bezeichnung, Beschreibung und Kategorie
             return _speiseRepository.SearchByOneTerm(safeBegriffe[0]);
         }
         else
         {
             // Mehrere Begriffe: Alle müssen irgendwo vorkommen
             return _speiseRepository.SearchByMultipleTerms(safeBegriffe);
         }
     }
     
     // Alle Speisen
     public List<Speise> GetAlleSpeisen()
     {
         return _speiseRepository.GetAll();
     }
     
     // Speise mit ID
     public Speise GetSpeiseByID(int id)
     {
         return _speiseRepository.GetByID(id);
     }
     
     // Neue Speise Anlegen
     public int AddSpeise(Speise speise)
     {
         _speiseValidator.Validate(speise);
         return _speiseRepository.Insert(speise);
     }
     
     // Speise Aktualisieren
     public void EditSpeise(Speise speise)
     {
         _speiseValidator.Validate(speise);
         _speiseRepository.Update(speise);
     }
     
     // Speise mit loeschkenzeichen versehen (Soft-Delete)
     public void DeleteSpeise(int id)
     {
         _speiseRepository.SetDeleted(id);
     }
     
     // === Hilfsmethoden === 
     
     // Erkennt ob Eingabe ein Preis ist 
     private bool IsPreis(string input, out decimal preis)
     {
         string normalized = input.Trim().Replace(',', '.');
         return decimal.TryParse(
             normalized,
             System.Globalization.NumberStyles.Any,
             System.Globalization.CultureInfo.InvariantCulture,
             out preis);
     }
     
    }
}
