using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Models;
using PizzeriaVesuv.DataAccess.Repositories;
using PizzeriaVesuv.Models.Models.DataAcces;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class UmsatzanalyseService
    {
        private readonly UmsatzRepository _umsatzRepo;

        // Dropdown-Werte — exakt so wie im UI-ComboBox.Items
        public const string ZEITRAUM_TAG    = "Letzter Tag";
        public const string ZEITRAUM_WOCHE  = "Letzte Woche";
        public const string ZEITRAUM_MONAT  = "Letzter Monat";

        public  UmsatzanalyseService()
        {
            _umsatzRepo = new UmsatzRepository();
        }

        // Hilfsmethode: endDatum aus startDatum + Dropdown berechnen 
        private DateTime BerechneEndDatum(DateTime startDatum, string zeitraum)
        {
            switch (zeitraum)
            {
                case ZEITRAUM_TAG:   return startDatum;                              // nur dieser Tag
                case ZEITRAUM_WOCHE: return startDatum.AddDays(-6);                  // 7 Tage
                case ZEITRAUM_MONAT: return startDatum.AddMonths(-1).AddDays(1);    // 1 Monat
                default:
                    throw new Exception($"Unbekannter Zeitraum: {zeitraum}");
            }
        }

        // Umsatz nach Gast
        public List<UmsatzAnalyseGast> GetUmsatzByGast(int gastId, DateTime startDatum, string zeitraum)
        {
            if (gastId <= 0)
                throw new Exception("Ungültige GastID.");

            DateTime endDatum = BerechneEndDatum(startDatum, zeitraum);
            return _umsatzRepo.GetUmsatzByGast(gastId, startDatum, endDatum);
        }

        // Umsatz nach Mitarbeiter
        public List<UmsatzAnalyseMitarbeiter> GetUmsatzByMitarbeiter(int personalnr, DateTime startDatum, string zeitraum)
        {
            if (personalnr <= 0)
                throw new Exception("Ungültige Personalnummer.");

            DateTime endDatum = BerechneEndDatum(startDatum, zeitraum);
            return _umsatzRepo.GetUmsatzByMitarbeiter(personalnr, startDatum, endDatum);
        }

        // Umsatz nach Tisch
        public List<UmsatzAnalyseTisch> GetUmsatzByTisch(int tischnr, DateTime startDatum, string zeitraum)
        {
            if (tischnr <= 0)
                throw new Exception("Ungültige Tischnummer.");

            DateTime endDatum = BerechneEndDatum(startDatum, zeitraum);
            return _umsatzRepo.GetUmsatzByTisch(tischnr, startDatum, endDatum);
        }

        // Umsatz Gesamt
        public List<UmsatzAnalyseGesamt> GetUmsatzGesamt(DateTime startDatum, string zeitraum)
        {
            DateTime endDatum = BerechneEndDatum(startDatum, zeitraum);
            return _umsatzRepo.GetUmsatzGesamt(startDatum, endDatum);
        }
    }
}
