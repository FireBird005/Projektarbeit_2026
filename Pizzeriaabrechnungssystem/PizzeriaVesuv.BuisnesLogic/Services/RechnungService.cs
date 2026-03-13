using PizzeriaVesuv.DataAcces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models.DataAcces;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class RechnungService
    {
        private readonly RechnungRepository _rechnungRepository;
        private readonly BestellpositionRepository _bestellpositionRepository;
        private readonly BestellungRepository _bestellungRepository;

        public RechnungService()
        {
            _rechnungRepository = new RechnungRepository();
            _rechnungRepository = new RechnungRepository();
            _bestellpositionRepository = new BestellpositionRepository();
        }

        // === Service Methoden ===

        // Neue Rechnung anlegen
        public int NeueRechnung(int belegungsid)
        {
            decimal gesamtbetrag = 0;
            var bestellpos = _bestellpositionRepository.GetByBelegungId(belegungsid);

            foreach (var pos in bestellpos)
            {
                gesamtbetrag += pos.Menge * pos.Einzelpreis;
            }

            var rechnung = new Rechnung
            {
                Belegungid = belegungsid,
                Gesamtbetrag = gesamtbetrag,
                Rechnungsdatum = DateTime.Now
            };
            return _rechnungRepository.Insert(rechnung);
        }

        // Alle Bestellpositionen einer RechnungsID Laden
        public List<BestellpositionDetails> GetAllBestellpositionenbyrechnungsID(int rechnungsid)
        {
            return _bestellpositionRepository.GetAllBestellpositionenByRechnungId(rechnungsid);
        }

        // Details einer Rechnung Laden
        public RechnungDetails GetRechnungDetails(int rechnungsid)
        {
            return _rechnungRepository.GetRechnungsuebersichtByrechnungid(rechnungsid);
        }
        
        // Alle Rechnungen Laden
        public List<Rechnung> GetAlleRechnungen()
        {
            return _rechnungRepository.GetAll();
        }
        
        // Alle Rechnungen mit Details Laden
        public List<RechnungDetails> GetAlleRechnungenMitDetails()
        {
            return _rechnungRepository.GetAlleRechnungenMitDetails();
        }

    }
}
