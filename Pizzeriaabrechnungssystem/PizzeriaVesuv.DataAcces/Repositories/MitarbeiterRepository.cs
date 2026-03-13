using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using PizzeriaVesuv.Entities;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class MitarbeiterRepository
    {
        private readonly DatabaseConnection _db;

        public MitarbeiterRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Stadart Methoden ===
        
        // Einzelnen Mitarbeiter Laden
        public Mitarbeiter GetMitarbeiterByID(int id)
        {
            string sql = $@"SELECT * FROM mitarbeiter WHERE personalnr = {id} AND loeschkennzeichen = false";
            
            DataTable table = _db.ExecuteQuery(sql);

            if (table.Rows.Count == 0) return null;
            
            return MapRowToMitarbeiter(table.Rows[0]);
        }
        
        // Alle Mitarbeiter Laden (Nur nicht gelöschte)
        public List<Mitarbeiter> GetALL()
        {
            string sql = "SELECT * FROM mitarbeiter WHERE loeschkennzeichen = false ORDER BY nachname, vorname";
            
            DataTable table = _db.ExecuteQuery(sql);
            
            return MapTableToList(table);
        }
        
        // Alle Mitarbeiter inkl. gelöschte (für Admin-Ansicht)
        public List<Mitarbeiter> GetAllIncludingDeleted()
        {
            string sql = "SELECT * FROM mitarbeiter ORDER BY nachname, vorname";
            DataTable table = _db.ExecuteQuery(sql);
            
            return MapTableToList(table);
        }
        
        // Neuen Mitarbeiter anlegen und ID zurückgeben
        public int Insert(Mitarbeiter mitarbeiter)
        {
            string sql = $@"INSERT INTO mitarbeiter (vorname, nachname, bereich)
                            VALUES ('{mitarbeiter.Vorname}', '{mitarbeiter.Nachname}', '{mitarbeiter.Bereich}');
                            SELECT LAST_INSERT_ID();";
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        // Mitarbeiter Aktualisieren
        public void Update(Mitarbeiter mitarbeiter)
        {
            string sql = $@"UPDATE mitarbeiter SET
                            vorname = '{mitarbeiter.Vorname}',
                            nachname = '{mitarbeiter.Nachname}',
                            bereich = '{mitarbeiter.Bereich}'
                            WHERE personalnr = {mitarbeiter.Personalnr};";
            _db.ExecuteQuery(sql);
        }
        
        // Mitarbeiter mit loeschkenzeichen markieren (Soft Delete)
        public void SetDeleted(int id)
        {
            string sql = $"UPDATE mitarbeiter SET loeschkennzeichen = true WHERE personalnr = {id};";
            _db.ExecuteNonQuery(sql);
        }
        
        // === Specielle Suchmethoden
        
        // Suche mit einem Begriff
        public List<Mitarbeiter> SearchByOneTearm(string search)
        {
            string sql = $@"SELECT * FROM mitarbeiter
                            WHERE vorname LIKE '%{search}%' 
                               OR nachname LIKE '%{search}%'
                            And loeschkennzeichen = false
                            ORDER BY nachname, vorname;";
            
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // Suche mit zwei Begriffen
        public List<Mitarbeiter> SearchByTwoTearm(string search1, string search2)
        {
            string sql = $@"SELECT * FROM mitarbeiter
                            WHERE ((vorname LIKE '%{search1}%' 
                                AND nachname = '%{search2}%')
                            OR (vorname LIKE '%{search2}%' 
                                AND nachname = '%{search1}%'))
                            AND loeschkennzeichen = false
                            ORDER BY nachname, vorname;";
            
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // Suche mit mehreren Begriffen (alle müssen vorkommen)
        public List<Mitarbeiter> SearchByMultipleTerms(List<string> begriffe)
        {
            string whereClause = "loeschkennzeichen = false";
        
            foreach (string begriff in begriffe)
            {
                whereClause += $" AND (vorname LIKE '%{begriff}%' OR nachname LIKE '%{begriff}%')";
            }
        
            string sql = $@"SELECT * FROM mitarbeiter 
                       WHERE {whereClause}
                       AND loeschkennzeichen = false
                       ORDER BY nachname, vorname";
        
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // === HILFSMETHODEN (Private) ===
        
        // Konvertiert eine DataRow in ein Gast-Objekt
        private Mitarbeiter MapRowToMitarbeiter(DataRow row)
        {
            return new Mitarbeiter
            {
                Personalnr = (int)row["Personalnr"],
                Vorname = row["Vorname"].ToString(),
                Nachname = row["Nachname"].ToString(),
                Bereich = row["Bereich"].ToString(),
                Loeschkennzeichen = Convert.ToBoolean(row["Loeschkennzeichen"]),
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Mitarbeiter> MapTableToList(DataTable table)
        {
            List<Mitarbeiter> liste = new List<Mitarbeiter>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToMitarbeiter(row));
            }
            
            return liste;
        }
        
    }
}
