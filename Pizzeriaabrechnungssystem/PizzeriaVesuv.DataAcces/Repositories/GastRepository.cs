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
    public class GastRepository
    {
        private readonly DatabaseConnection _db;
        
        public  GastRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Standart Methoden ===
        
        // Einzelnen Gast laden
        public Gast GettByid(int id)
        {
            string sql = $@"SELECT * FROM gast WHERE gastid = {id} AND loeschkennzeichen = false";
            
            DataTable table = _db.ExecuteQuery(sql);

            if (table.Rows.Count == 0) return null;
            
            return MapRowToGast(table.Rows[0]);
        }
        
        // Alle Gäste laden (nur nicht gelöschte)
        public List<Gast> GetAll()
        {
            string sql = "SELECT * FROM gast WHERE loeschkennzeichen = false ORDER BY nachname, vorname";
            DataTable table = _db.ExecuteQuery(sql);
            
            return MapTableToList(table);
        }
        
        // Alle Gäste inkl. gelöschte (für Admin-Ansicht)
        public List<Gast> GetAllIncludingDeleted()
        {
            string sql = "SELECT * FROM gast ORDER BY nachname, vorname";
            DataTable table = _db.ExecuteQuery(sql);
            
            return MapTableToList(table);
        }
        
        // Neuen Gast anlegen und ID zurückgeben
        public int Insert(Gast gast)
        {
            string sql = $@"INSERT INTO gast (vorname, nachname, telefon)
                            VALUES ('{gast.Vorname}', '{gast.Nachname}', '{gast.Telefon}');
                            SELECT LAST_INSERT_ID();";
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        // Gast Aktualisieren
        public void Update(Gast gast)
        {
            string sql = $@"UPDATE gast SET
                            vorname = '{gast.Vorname}',
                            nachname = '{gast.Nachname}',
                            telefon = '{gast.Telefon}'
                            WHERE gastid = '{gast.Gastid}';";
            _db.ExecuteNonQuery(sql);
        }
        
        // Gast mit loeschkenzeichen markieren (Soft Delete)
        public void SetDeleted(int id)
        {
            string sql = $"UPDATE gast SET loeschkennzeichen = true WHERE gastid = {id};";
            _db.ExecuteNonQuery(sql);
        }
        
        // Gast Wiederherstellen
        public void Restore(int gastid)
        {
            string sql = $"UPDATE gast SET loeschkennzeichen = false WHERE gastid = {gastid}; ";
            _db.ExecuteNonQuery(sql);
        }
        
        // Gast permanent löschen (nur für Admin)
        public void DeletePermanent(int gastid)
        {
            string sql = $"DELETE FROM gast WHERE gastid = {gastid}";
            _db.ExecuteNonQuery(sql);
        }
        
        // === Specielle Suchmethoden ===
        
        // Gast nach Name suchen 
        
        // Suche mit einem Begriff
        public List<Gast> SearchByOneTerm(string search)
        {
            string sql = $@"SELECT * FROM gast 
                                WHERE (vorname LIKE '%{search}%') 
                                        OR nachname LIKE '%{search}%' 
                                    AND loeschkennzeichen = false 
                                ORDER BY nachname, vorname";
            
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // Suche mit zwei Begriffen (Vorname + Nachname)
        public List<Gast> SearchByTwoTerms(string search1, string search2)
        {
            string sql = $@"SELECT * FROM gast 
                                WHERE ((vorname LIKE '%{search1}%' 
                                            AND nachname LIKE '%{search2}%') 
                                           OR (vorname LIKE '%{search1}%' 
                                                   AND nachname LIKE '%{search2}%')) 
                                AND loeschkennzeichen = false 
                                ORDER BY nachname, vorname";
            
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // Suche mit mehreren Begriffen (alle müssen vorkommen)
        public List<Gast> SearchByMultipleTerms(List<string> begriffe)
        {
            string whereClause = "loeschkennzeichen = false";
        
            foreach (string begriff in begriffe)
            {
                whereClause += $" AND (vorname LIKE '%{begriff}%' OR nachname LIKE '%{begriff}%')";
            }
        
            string sql = $@"SELECT * FROM gast 
                       WHERE {whereClause}
                       AND loeschkennzeichen = false
                       ORDER BY nachname, vorname";
        
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // Gast nach Telefonnummer suchen (exakt)
        public List<Gast> GetByTelefon(string telefon)
        {
            string sql = $@"SELECT * FROM gast
                            WHERE telefon LIKE '%{telefon}%'
                            AND loeschkennzeichen = false";
            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0) return null;
            
            return MapTableToList(table);
        }
        
        // Prüfe ob Gast exestiert
        public bool ExistsById(int gastid)
        {
            string sql = $@"SELECT COUNT(*) FROM gast WHERE gastid = {gastid} AND loeschkennzeichen = false";
            DataTable table = _db.ExecuteQuery(sql);
            
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        }
        
        // Prüfe, ob Gast Exestiert, aber gelöscht ist
        public bool DelExistsByID(int id)
        {
            string sql = $" SELECT COUNT(*) FROM gast WHERE gastid = {id} AND loeschkennzeichen = true";
            DataTable table = _db.ExecuteQuery(sql);
            
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        }
        
        // Prüfe, ob Telefonnumer bereits Exestiert
        public bool TelefonExists(string telefon, int? excludeGastid = null)
        {
            string sql = $@"SELECT COUNT(*) FROM gast
                            WHERE telefon = '{telefon}'
                            AND loeschkennzeichen = false";

            if (excludeGastid.HasValue)
                sql += $" AND gastid != {excludeGastid.Value}";
            
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        }
        
        // === Statistik-Methoden ===
        
        // Anzahl aller Gäste
        public int GetCount()
        {
            string sql = "Select COUNT(*) FROM Gast WHERE loeschkennzeichen = false";
            DataTable table = _db.ExecuteQuery(sql);
            
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        
        // === HILFSMETHODEN (Private) ===
        
        // Konvertiert eine DataRow in ein Gast-Objekt
        private Gast MapRowToGast(DataRow row)
        {
            return new Gast
            {
                Gastid = (int)row["GastID"],
                Vorname = row["Vorname"].ToString(),
                Nachname = row["Nachname"].ToString(),
                Telefon = row["Telefon"].ToString(),
                Loeschkenzeichen = Convert.ToBoolean(row["Loeschkennzeichen"]),
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Gast> MapTableToList(DataTable table)
        {
            List<Gast> liste = new List<Gast>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToGast(row));
            }
            
            return liste;
        }
    }
    
}
        


    
