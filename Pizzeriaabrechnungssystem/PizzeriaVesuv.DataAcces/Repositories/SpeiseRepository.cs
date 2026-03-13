using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using PizzeriaVesuv.Entities;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class SpeiseRepository
    {
        private readonly DatabaseConnection _db;
        
        public  SpeiseRepository()
        {
            _db = new DatabaseConnection();
        } 
        
        // === Standart Methoden ===
        
        // Einzelne Speise Laden
        public Speise GetByID(int id)
        {
            string sql = $"SELECT * FROM speise WHERE speiseid = {id} AND loeschkennzeichen = false";
            
            DataTable table = _db.ExecuteQuery(sql);
            
            return MapRowToSpeise(table.Rows[0]);
        }
        
        // Alle Speisen Laden
        public List<Speise> GetAll()
        {
            string sql = "SELECT * FROM speise WHERE loeschkennzeichen = false ORDER BY bezeichnung";
            DataTable table = _db.ExecuteQuery(sql);
            
            return  MapTableToList(table);
        }
        
        // Neue Speise anlegen
        public int Insert(Speise speise)
        {
            string sql = $@"INSERT INTO speise (bezeichnung, beschreibung, kategorie, preis,  loeschkennzeichen)
                            VALUES ('{speise.Bezeichnung}', '{speise.Beschreibung}', '{speise.Kategorie}', @preis, false);
                            SELECT LAST_INSERT_ID();";

            MySqlParameter[] parameters = 
            {
                new MySqlParameter("@preis", speise.Preis)
            };

            DataTable table = _db.ExecuteQuery(sql, parameters);
            
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        // Speise Aktualisiert
        public void Update(Speise speise)
        {
            string sql = $@"UPDATE speise SET
                            speiseid = '{speise.Speiseid}', 
                            bezeichnung = '{speise.Bezeichnung}',
                            beschreibung = '{speise.Beschreibung}',
                            kategorie = '{speise.Kategorie}',
                            preis = @preis,
                            loeschkennzeichen = false;";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@preis", speise.Preis)
            };

            _db.ExecuteNonQuery(sql, parameters);
        }
        
        // Speise mit Loeschkenzeichen markieren (Soft Delete)
        public void SetDeleted(int id)
        {
            string sql = $"UPDATE speise SET loeschkennzeichen = true WHERE speiseid = {id};";
            
            _db.ExecuteNonQuery(sql);
        }
        
        // Speise Wiederherstellen 
        public void Restore(int id)
        {
            string sql = $"UPDATE speise SET loeschkennzeichen = false WHERE speiseid = {id};";
            
            _db.ExecuteNonQuery(sql);
        }
        
        // === SUCH-METHODEN ===

        // Exakte Preissuche 
        public List<Speise> GetByPreis(decimal preis)
        {
            string preisStr = preis.ToString(System.Globalization.CultureInfo.InvariantCulture);
            string sql = $"SELECT * FROM speise " +
                         $"WHERE preis = {preisStr} AND loeschkennzeichen = false " +
                         $"ORDER BY bezeichnung";
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }

        // Ein Begriff: Suche in Bezeichnung, Beschreibung, Kategorie
        public List<Speise> SearchByOneTerm(string begriff)
        {
            string sql = $"SELECT * FROM speise " +
                         $"WHERE (bezeichnung LIKE '%{begriff}%' " +
                         $"   OR beschreibung LIKE '%{begriff}%' " +
                         $"   OR kategorie LIKE '%{begriff}%') " +
                         $"AND loeschkennzeichen = false " +
                         $"ORDER BY kategorie, bezeichnung";
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }

        // Mehrere Begriffe: ALLE müssen irgendwo vorkommen (AND-Verknüpfung)
        public List<Speise> SearchByMultipleTerms(List<string> begriffe)
        {
            // Jeder Begriff muss in mindestens einem Feld vorkommen
            var bedingungen = begriffe.Select(b =>
                $"(bezeichnung LIKE '%{b}%' OR beschreibung LIKE '%{b}%' OR kategorie LIKE '%{b}%')");

            string whereClause = string.Join(" AND ", bedingungen);
            string sql = $"SELECT * FROM speise " +
                         $"WHERE {whereClause} AND loeschkennzeichen = false " +
                         $"ORDER BY kategorie, bezeichnung";
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);
        }
        
        // === HILFSMETHODEN (Private) ===
        
        // Konvertiert eine DataRow in ein Speise-Objekt
        private Speise MapRowToSpeise(DataRow row)
        {
            return new Speise
            {
                Speiseid = (int)row["Speiseid"],
                Bezeichnung = row["Bezeichnung"].ToString(),
                Beschreibung = row["Beschreibung"].ToString(),
                Kategorie = row["Kategorie"].ToString(),
                Preis = (decimal)row["Preis"],
                Loeschkennzeichen = Convert.ToBoolean(row["Loeschkennzeichen"])
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Speise> MapTableToList(DataTable table)
        {
            List<Speise> liste = new List<Speise>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToSpeise(row));
            }
            
            return liste;
        }
        
    }
}
