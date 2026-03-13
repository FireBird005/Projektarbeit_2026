using MySqlConnector;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models.DataAcces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class BestellpositionRepository
    {
        private readonly DatabaseConnection _db;
        
        public  BestellpositionRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Standart Methoden ===
        
        // Einzelne Bestellposition Laden
        public Bestellposition GetByID(int id)
        {
            string sql = $"SELECT * FROM bestellposition WHERE bestellposid = {id}";
            
            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0) return null;
            
            return MapRowToBestellposition(table.Rows[0]);
        }
        
        // Neue Bestellposition Anlegen
        public int Insert(Bestellposition bestellposition)
        {
            string preis = bestellposition.Einzelpreis
                .ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

            string sql = $"INSERT INTO bestellposition (menge, einzelpreis, bestellungid, speiseid) " +
                         $"VALUES ({bestellposition.Menge}, @einzelpreis, " +
                         $"{bestellposition.Bestellungid}, {bestellposition.Speiseid}); " +
                         $"SELECT LAST_INSERT_ID();";

            MySqlParameter[] parameters = 
            {
                new MySqlParameter("@einzelpreis", bestellposition.Einzelpreis)
            };
            DataTable table = _db.ExecuteQuery(sql, parameters);
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        //Bestellposition Aktualisieren
        public void Update(Bestellposition bestellposition)
        {
            string sql = $@"UPDATE bestellposition SET
                            bestellposid = '{bestellposition.Bestellposid}',
                            menge = '{bestellposition.Menge}',
                            einzelpreis = @einzelpreis,
                            bestellungid = '{bestellposition.Bestellungid}',
                            speiseid = '{bestellposition.Speiseid}';";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@einzelpreis", bestellposition.Einzelpreis)
            };

            _db.ExecuteNonQuery(sql, parameters);
        }
        
        // Alle Positionen einer Bestellung Laden
        public List<Bestellposition> GetByBestellungId(int id)
        {
            string sql = $"SELECT * FROM bestellposition WHERE bestellungid = {id}";
            
            DataTable table = _db.ExecuteQuery(sql);
            if (table.Rows.Count == 0) return new List<Bestellposition>();
            return MapTableToList(table);
        }
        
        // Bestellpositionen mit belegungsid laden
        public List<Bestellposition> GetByBelegungId(int belegungId)
         {
             string sql = $"SELECT bp.* FROM bestellposition bp JOIN bestellung b ON bp.bestellungid = b.bestellungsid WHERE b.belegungid = {belegungId}";
             return MapTableToList(_db.ExecuteQuery(sql));
         }

        // Alle Bestellpositionen per rechnungid laden
        public List<BestellpositionDetails> GetAllBestellpositionenByRechnungId(int rechnungId)
        {
            string sql = $@"SELECT
                                bp.bestellposid,
                                s.bezeichnung,
                                s.kategorie,
                                bp.menge,
                                bp.einzelpreis,
                                (bp.menge * bp.einzelpreis)          AS gesamtpreis
                            FROM rechnung r
                            JOIN tischbelegung  tb ON r.belegungid      = tb.belegungid
                            JOIN bestellung      b ON tb.belegungid     = b.belegungid
                            JOIN bestellposition bp ON b.bestellungsid  = bp.bestellungid
                            JOIN speise          s ON bp.speiseid       = s.speiseid
                            WHERE r.rechnungid = {rechnungId}   -- ? = gew�nschte Rechnungs-ID";

            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToBestellpositionList(table);
        }
        
        // Küchenansicht für Aktuellles datum und Slot
        public List<KuechenansichtPosition> GetKuechenansicht(DateTime datum, int slot)
        {
            string sql = $@"
                SELECT
                    bp.bestellposid,
                    bp.menge,
                    bp.einzelpreis,
                    s.bezeichnung,
                    s.kategorie,
                    b.zeitpunkt      AS bestellzeitpunkt,
                    b.bestellungsid,
                    tb.tischnr,
                    t.lage
                FROM bestellposition bp
                JOIN bestellung b     ON bp.bestellungid  = b.bestellungsid
                JOIN tischbelegung tb ON b.belegungid     = tb.belegungid
                JOIN speise s         ON bp.speiseid      = s.speiseid
                JOIN tisch t          ON tb.tischnr       = t.tischnr
                WHERE tb.datum = '{datum:yyyy-MM-dd}'
                  AND tb.slot  = {slot}
                ORDER BY tb.tischnr, b.zeitpunkt";

            DataTable table = _db.ExecuteQuery(sql);
            List<KuechenansichtPosition> liste = new List<KuechenansichtPosition>();

            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToKuechenansicht(row));
            }

            return liste;
        }

        // === HILFSMETHODEN (Private) ===

        // Konvertiert eine DataRow in ein Bestellpositionen-Objekt
        private Bestellposition MapRowToBestellposition(DataRow row)
        {
            return new Bestellposition
            {
                Bestellposid = Convert.ToInt32(row["bestellposid"]),
                Bestellungid = Convert.ToInt32(row["bestellungid"]),
                Speiseid     = Convert.ToInt32(row["speiseid"]),
                Menge        = Convert.ToInt32(row["menge"]),
                Einzelpreis  = Convert.ToDecimal(row["einzelpreis"])
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Bestellposition> MapTableToList(DataTable table)
        {
            List<Bestellposition> liste = new List<Bestellposition>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToBestellposition(row));
            }
            
            return liste;
        }

        // Konvertiert eine DataRow in ein Bestellpositionen-Objekt (Join)
        private BestellpositionDetails MapRowToBestellpositionDetails(DataRow row)
        {
            return new BestellpositionDetails
            {
                BestellposId = Convert.ToInt32(row["bestellposid"]),
                Menge = Convert.ToInt32(row["menge"]),
                Einzelpreis = Convert.ToDecimal(row["einzelpreis"]),
                Gesamtpreis = Convert.ToDecimal(row["gesamtpreis"]),
                Bezeichnung = row["bezeichnung"].ToString(),
                Kategorie = row["kategorie"].ToString()
            };
        }

        // Konvertiert eine DataTable in eine List<BestellpositionDetails>
        private List<BestellpositionDetails> MapTableToBestellpositionList(DataTable table)
        {
            List<BestellpositionDetails> liste = new List<BestellpositionDetails>();
            foreach (DataRow row in table.Rows)
                liste.Add(MapRowToBestellpositionDetails(row));
            return liste;
        }
        
        private KuechenansichtPosition MapRowToKuechenansicht(DataRow row)
        {
            return new KuechenansichtPosition
            {
                BestellposId       = (int)row["bestellposid"],
                Menge              = (int)row["menge"],
                Einzelpreis        = (decimal)row["einzelpreis"],
                SpeisenBezeichnung = row["bezeichnung"].ToString(),
                Kategorie          = row["kategorie"].ToString(),
                Bestellzeitpunkt   = (DateTime)row["bestellzeitpunkt"],
                BestellungsId      = (int)row["bestellungsid"],
                TischNr            = (int)row["tischnr"],
                Lage               = row["lage"].ToString()
            };
        }
    }
}