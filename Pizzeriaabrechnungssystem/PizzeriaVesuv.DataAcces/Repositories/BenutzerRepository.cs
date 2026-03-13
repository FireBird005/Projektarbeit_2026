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
    public class BenutzerRepository
    {
        private readonly DatabaseConnection _db;
        
        public  BenutzerRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // Neuen Benutzer Anlegen
        public void Insert(Benutzer benutzer)
        {
            string sql = $@"INSERT INTO benutzer (benutzername, passworthash, aktiv, personalnr)
                            VALUES ('{benutzer.Benutzername}', '{benutzer.Passworthash}', true, '{benutzer.Personalnr}');";
            _db.ExecuteQuery(sql);
        }
        
        // Benutzer Aktualisieren
        public void Update(Benutzer benutzer)
        {
            string sql = $@"UPDATE benutzer SET 
                            benutzername = '{benutzer.Benutzername}'
                            WHERE benutzerid = '{benutzer.Benutzerid}';";
            _db.ExecuteQuery(sql);
        }
        
        // Password Aktualisieren
        public void UpdatePassword(Benutzer benutzer)
        {
            string sql = $@"UPDATE benutzer SET  passworthash = '{benutzer.Passworthash}' WHERE benutzerid = '{benutzer.Benutzerid}';";
            _db.ExecuteQuery(sql);
        }
        
        // Benutzer mit Benutzernahmen ausgeben
        public Benutzer GetByBenutzername(string benutzername)
        {
            string sql = $"SELECT * FROM benutzer WHERE benutzername = '{benutzername}' AND aktiv = true";
            DataTable table = _db.ExecuteQuery(sql);
            return table.Rows.Count == 0 ? null : MapRowToBenutzer(table.Rows[0]);
        }
        
        // Einzelnen benutzer durch Personalnr Laden
        public Benutzer GetBenutzerByPersonalNr(int id)
        {
            string sql = $@"SELECT * FROM benutzer WHERE personalnr = {id} AND aktiv = true";
            
            DataTable table = _db.ExecuteQuery(sql);

            if (table.Rows.Count == 0) return null;
            
            return MapRowToBenutzer(table.Rows[0]);
        }
        
        // 
        public void SetAktivFalse(int id)
        {
            string sql = $"UPDATE benutzer SET aktiv = false WHERE personalnr = {id};";
            _db.ExecuteNonQuery(sql);
        }
        
        // === Hilfsmethoden ===

        private Benutzer MapRowToBenutzer(DataRow row)
        {
            return new Benutzer
            {
                Benutzerid = int.Parse(row["benutzerid"].ToString()),
                Benutzername = row["benutzername"].ToString(),
                Passworthash = row["passworthash"].ToString(),
                Aktiv = Convert.ToBoolean(row["aktiv"]),
                Personalnr = row["personalnr"] == DBNull.Value ? null : (int?)int.Parse(row["personalnr"].ToString())
            };
        }

        
    }
}