using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.DataAcces.Repositories;
using PizzeriaVesuv.Models.Models_DataAcces;
using PizzeriaVesuv.Models.Models.DataAcces;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class BestellungService
    {
        private readonly TischbelegungRepository _tischbelegungRepository;
        private readonly SpeiseRepository _speiseRepository;
        private readonly BestellpositionRepository _bestellpositionRepository;
        private readonly BestellungRepository _bestellungRepository;
        private readonly SlotService _slotService;

        public BestellungService()
        {
            _tischbelegungRepository = new TischbelegungRepository();
            _speiseRepository = new SpeiseRepository();
            _bestellpositionRepository = new BestellpositionRepository();
            _bestellungRepository = new BestellungRepository();
            _slotService = SlotService.Instance;;
        }
        
        // === Service Methoden ===
        
        // Neue Bestellung mit mehreren Positionen aufnehmen
        public int NeueBestellung(int belegungsid, int personalnr, List<Bestellposition> positionen)
        {
            if (positionen == null || positionen.Count == 0)
                throw new Exception("Mindestens eine Speise erforderlich!");
            
            // 1. Bestellung anlegen -> neue Id holen
            var bestellung = new Bestellung
            {
                Zeitpunkt = DateTime.Now,
                Belegungid = belegungsid,
                Personalnr = personalnr
            };
            int neueid = _bestellungRepository.Insert(bestellung);
            
            // 2. Jede Position mit der neuen Id Speichern
            foreach (var pos in positionen)
            {
                pos.Bestellungid = neueid;
                _bestellpositionRepository.Insert(pos);
            }

            return neueid;
        }
        
        // Alle bisherigen Positionen eines Tisches laden
        public List<Bestellposition> GetAllePositionenFuerBelegung(int belegungId)
        {
            var allePositionen = new List<Bestellposition>();
            var bestellungen = _bestellungRepository.GetByBelegungId(belegungId);
    
            foreach (var bestellung in bestellungen)
            {
                var positionen = _bestellpositionRepository.GetByBestellungId(bestellung.Bestellungid);
                allePositionen.AddRange(positionen);
            }
            return allePositionen;
        }
        
        
        
        // Bestellung einsehen (mit Join)
        public List<BestellungDetails> GetBestellungdetails(int id)
        {
            return _bestellungRepository.GetBestellungMitDetails(id);
        }
        
        public double GesamtpreisBerechnen(List<Bestellposition> positionen)
        {
            double gesamt = 0;
            foreach (Bestellposition pos in positionen)
                gesamt += (double)pos.Einzelpreis * pos.Menge;
            return gesamt;
        }
        
        // Küchenansicht für aktuellen Slot und Datum
        public List<KuechenansichtPosition> GetKüchenansicht()
        {
            return _bestellpositionRepository.GetKuechenansicht(DateTime.Now, _slotService.GetSlotInt());
        }
    }
}
