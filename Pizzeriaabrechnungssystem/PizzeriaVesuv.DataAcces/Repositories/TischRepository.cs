using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_DataAcces;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class TischRepository
    {
         private readonly DatabaseConnection _db;
        
        public TischRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Standart Methoden ===
        
        // Einzelnen Tisch Laden (Nur nicht gelöschte)
        public Tisch GetByID(int id)
        {
            string sql = $@"SELECT * FROM tisch WHERE tischnr = {id} AND loeschkennzeichen = false";
           
            DataTable table = _db.ExecuteQuery(sql);
            if (table.Rows.Count == 0) return null;
            
            return MapRowToTisch(table.Rows[0]);
        }
        
        // Alle Tische Laden (nur nicht gelöschte)
        public List<Tisch> GetAll()
        {
            string sql = @"SELECT * FROM tisch WHERE loeschkennzeichen = false ORDER BY tischnr";
           
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // Neuen Tisch Anlegen und ID zurück
        public int Insert(Tisch tisch)
        {
            string sql = $@"INSERT INTO tisch (plaetze, lage)
                            VALUES ('{tisch.Plaetze}', '{tisch.Lage}');
                            SELECT LAST_INSERT_ID();";
            
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        // Tisch Aktualisieren
        public void Update(Tisch tisch)
        {
            string sql = $@"UPDATE tisch SET
                            plaetze = '{tisch.Plaetze}',
                            lage = '{tisch.Lage}'
                            WHERE tischnr = '{tisch.Tischnr}'";
            
            _db.ExecuteQuery(sql);
        }
        
        // Tisch mit loeschkenzeichen markieren (Soft Delete)
        public void SetDelete(int id)
        {
            string sql = $@"UPDATE tisch SET loeschkennzeichen = true WHERE tischnr = '{id}'";
            
            _db.ExecuteQuery(sql);
        }
        
        // Tisch Wiederherstellen 
        public void Restore(int id)
        {
            string sql = $@"UPDATE tisch SET loeschkennzeichen = true WHERE tischnr = '{id}'";
            
            _db.ExecuteQuery(sql);
        }
        
        // Prüfe, ob Tisch Exestiert 
        public bool ExistsByID(int id)
        {
            string sql = $@"SELECT COUNT(*) FROM tisch where tischnr = '{id}' AND loeschkennzeichen = false";
            DataTable table = _db.ExecuteQuery(sql);
            
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        }
        
        // Prüfe, ob Tisch Exestiert, aber gelöscht ist
        public bool DelExistsByID(int id)
        {
            string sql = $"SELECT COUNT(*) FROM tisch where tischnr = '{id}' AND  loeschkennzeichen = true";
            DataTable table = _db.ExecuteQuery(sql);
                
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        } 
        
        // Tische mit mindestanzahl an plätzen
        public List<Tisch> GetTischeMitMinPlaetze(int minPlaetze)
        {
            string sql = $"SELECT * FROM tisch " +
                         $"WHERE plaetze >= {minPlaetze} " +
                         $"AND loeschkennzeichen = false " +
                         $"ORDER BY plaetze ASC";
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // === JOIN-Methode für aktuellen Slot ===
        
        /// Lädt alle Tische mit Belegungsinformationen für ein bestimmtes Datum und Slot

        public List<TischBelegungDetails> GetTischeMitBelegung(DateTime datum, int slot)
        {
            string sql = $@"
                SELECT 
                    t.tischnr,
                    t.plaetze,
                    t.lage,
                    tb.belegungid,
                    IFNULL(tb.datum, r.datum)                     AS datum,
                    IFNULL(tb.slot, r.slot)                       AS slot,
                    IFNULL(tb.personenanzahl, r.personenanzahl)   AS personenanzahl,
                    g.gastid AS gastid,
                    g.vorname AS gastvorname,
                    g.nachname AS gastnachname,
                    g.telefon AS gasttelefon,
                    m.personalnr,
                    m.vorname AS mitarbeitervorname,
                    m.nachname AS mitarbeiternachname,
                    r.reservierungsstatus AS tischreservierungsstatus
                FROM tisch t
                LEFT JOIN tischbelegung tb 
                    ON t.tischnr = tb.tischnr 
                    AND tb.datum = '{datum:yyyy-MM-dd}' 
                    AND tb.slot = {slot}
                LEFT JOIN reservierung r
                    ON t.tischnr = r.tischnr
                    AND r.datum = '{datum:yyyy-MM-dd}'
                    AND r.slot = {slot}
                    AND r.reservierungsstatus != 'Storniert'
                LEFT JOIN gast g 
                    ON g.gastid = IFNULL(tb.gastid, r.gastid)
                    AND g.loeschkennzeichen = false
                LEFT JOIN mitarbeiter m 
                    ON tb.personalnr = m.personalnr 
                    AND m.loeschkennzeichen = false
                WHERE t.loeschkennzeichen = false
                ORDER BY t.tischnr";
            
            DataTable table = _db.ExecuteQuery(sql);
            return MapToTischBelegungDetailsList(table);
        }
        
        /// Lädt Details für einen bestimmten Tisch im aktuellen Slot
        public TischBelegungDetails GetDetailsById(int tischNr, DateTime datum, int slot)
        {
            string sql = $@"
                SELECT 
                    t.tischnr,
                    t.plaetze,
                    t.lage,
                    tb.belegungid,
                    IFNULL(tb.datum, r.datum)                     AS datum,
                    IFNULL(tb.slot, r.slot)                       AS slot,
                    IFNULL(tb.personenanzahl, r.personenanzahl)   AS personenanzahl,
                    IFNULL(tb.gastid, r.gastid)                   AS gastid,
                    g.gastid,
                    g.vorname AS gastvorname,
                    g.nachname AS gastnachname,
                    g.telefon AS gasttelefon,
                    m.personalnr,
                    m.vorname AS mitarbeitervorname,
                    m.nachname AS mitarbeiternachname,
                    r.reservierungsstatus AS tischreservierungsstatus
                FROM tisch t
                LEFT JOIN tischbelegung tb 
                    ON t.tischnr = tb.tischnr 
                    AND tb.datum = '{datum:yyyy-MM-dd}' 
                    AND tb.slot = {slot}
                LEFT JOIN reservierung r
                    ON t.tischnr = r.tischnr
                    AND r.datum = '{datum:yyyy-MM-dd}'
                    AND r.slot = {slot}
                    AND r.reservierungsstatus != 'Storniert'
                LEFT JOIN gast g 
                    ON g.gastid = IFNULL(tb.gastid, r.gastid)
                    AND g.loeschkennzeichen = false
                LEFT JOIN mitarbeiter m 
                    ON tb.personalnr = m.personalnr 
                    AND m.loeschkennzeichen = false
                WHERE t.loeschkennzeichen = false
                AND t.tischnr = {tischNr}
                ORDER BY t.tischnr";
            
            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0) return null;
            
            return MapRowToTischBelegungDetails(table.Rows[0]);
        }
        
        // === HILFSMETHODEN (Private) ===
        
        private Tisch MapRowToTisch(DataRow row)
        {
            return new Tisch
            {
                Tischnr = (int)row["Tischnr"],
                Plaetze = (int)row["Plaetze"],
                Lage = row["Lage"].ToString(),
                Loeschkennzeichen = Convert.ToBoolean(row["Loeschkennzeichen"]),
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Tisch> MapTableToList(DataTable table)
        {
            List<Tisch> liste = new List<Tisch>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToTisch(row));
            }
            
            return liste;
        }
        
        private TischBelegungDetails MapRowToTischBelegungDetails(DataRow row)
        {
            return new TischBelegungDetails
            {
                // TISCH
                TischNr = Convert.ToInt32(row["tischnr"]),
                Plaetze = Convert.ToInt32(row["plaetze"]),
                Lage = row["lage"].ToString(),
                
                // TISCHBELEGUNG (nullable bei freien Tischen)
                BelegungID = row["belegungid"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["belegungid"]),
                Datum = row["datum"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["datum"]),
                Slot = row["slot"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["slot"]),
                Personenanzahl = row["personenanzahl"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["personenanzahl"]),
                
                // GAST (nullable bei freien Tischen)
                GastID = row["gastid"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["gastid"]),
                GastVorname = row["gastvorname"] == DBNull.Value ? null : row["gastvorname"].ToString(),
                GastNachname = row["gastnachname"] == DBNull.Value ? null : row["gastnachname"].ToString(),
                GastTelefon = row["gasttelefon"] == DBNull.Value ? null : row["gasttelefon"].ToString(),
                
                // MITARBEITER (nullable)
                PersonalNr = row["personalnr"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["personalnr"]),
                MitarbeiterVorname = row["mitarbeitervorname"] == DBNull.Value ? null : row["mitarbeitervorname"].ToString(),
                MitarbeiterNachname = row["mitarbeiternachname"] == DBNull.Value ? null : row["mitarbeiternachname"].ToString(),
                
                // Resservierung (nullable)
                ReservierungStatus = row["tischreservierungsstatus"] == DBNull.Value ? null : row ["tischreservierungsstatus"].ToString()
            };
        }
        
        private List<TischBelegungDetails> MapToTischBelegungDetailsList(DataTable table)
        {
            List<TischBelegungDetails> liste = new List<TischBelegungDetails>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToTischBelegungDetails(row));
            }
            
            return liste;
        }
    }
}
