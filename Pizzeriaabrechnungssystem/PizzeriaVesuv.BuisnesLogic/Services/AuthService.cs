using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.DataAcces;
using PizzeriaVesuv.DataAcces.Repositories;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class AuthService
    {
        private readonly BenutzerRepository _benutzerRepository;
        
        public AuthService()
        {
            _benutzerRepository = new BenutzerRepository();
        }
        
        // === Main Methoden ===
        // Login 
        public void Login(Benutzer  benutzer)
        {
            if (string.IsNullOrWhiteSpace(benutzer.Benutzername))
                throw new Exception("Benutzername erforderlich!");

            Benutzer newbenutzer = _benutzerRepository.GetByBenutzername(benutzer.Benutzername);

            if (newbenutzer == null)
                throw new Exception("Benutzer nicht gefunden!");

            // Passwort prüfen (Hash-Vergleich)
            if (newbenutzer.Passworthash != HashPasswort(benutzer.Passwordnonhash))
                throw new Exception("Falsches Passwort!"); 

        }

        public bool IstMitarbeiter(Benutzer benutzer)
        {
            return benutzer.Personalnr.HasValue;  // Hat er eine PersonalNr? Dann ist er Mitarbeiter
        }
        
        
        
        // === Hilfsmethoden ===
        //Hash Logik 
        public string HashPasswort(string passwort)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwort));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }
    }
}
