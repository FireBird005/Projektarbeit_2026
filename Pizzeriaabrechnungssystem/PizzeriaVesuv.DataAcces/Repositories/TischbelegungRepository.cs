using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
namespace PizzeriaVesuv.DataAcces.Repositories

{
    public class TischbelegungRepository
    {
        private readonly DatabaseConnection _db;
        
        public  TischbelegungRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Standart Methoden ===
        
        // Neue Tischbelegung anlegen
        public int Insert(Tischbelegung tischbelegung)
        {
            string reservierungid = tischbelegung.Reservierungid.HasValue
                ? $"'{tischbelegung.Reservierungid.Value}'"
                : "NULL";
            
            string sql =
                $@"INSERT INTO Tischbelegung (datum, slot, personenanzahl, tischnr, gastid, personalnr, reservierungid)
                            VALUES ('{tischbelegung.Datum:yyyy-MM-dd}', '{tischbelegung.Slot}', '{tischbelegung.Personenanzahl}', '{tischbelegung.Tischnr}', '{tischbelegung.Gastid}', '{tischbelegung.Personalnr}', {reservierungid});
                            SELECT LAST_INSERT_ID();";
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        // Überprüfe, ob Tisch belegt ist
        public bool CheckBelegung(DateTime datum, int slot, int tischnr)
        {
            string sql = $"SELECT COUNT(*) FROM tischbelegung WHERE datum = '{datum:yyyy-MM-dd}' AND slot = {slot} AND tischnr = {tischnr}";
            DataTable table = _db.ExecuteQuery(sql);
            
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        }
        
        // Einzelne Tischbelegung laden (datum, slot, tischnr)
        public Tischbelegung GetByTisch(DateTime datum, int slot, int tischnr)
        {
            string sql = $"SELECT * FROM tischbelegung WHERE datum = {datum} AND slot = {slot} AND tischnr = {tischnr}";
            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0) return null;
            
            return mapRowToTischbelegung(table.Rows[0]);
        }
        
        // === HILFSMETHODEN (Private) ===
        
        // Konvertiert eine DataRow in ein Gast-Objekt
        private Tischbelegung mapRowToTischbelegung(DataRow row)
        {
            return new Tischbelegung
            {
                Belegungid = (int)row["Belegungid"], 
                Datum = (DateTime)row["Datum"],
                Slot = (int)row["Slot"],
                Personenanzahl = (int)row["Personenanzahl"],
                Tischnr  = (int)row["Tischnr"],
                Gastid = (int)row["Gastid"],
                Personalnr = (int)row["Personalnr"],
                Reservierungid  = (int)row["Reservierungid"]
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Tischbelegung> MapTableToList(DataTable table)
        {
            List<Tischbelegung> liste = new List<Tischbelegung>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(mapRowToTischbelegung(row));
            }
            
            return liste;
        }
        
    }
}