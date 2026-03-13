using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_DataAcces;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class BestellungRepository
    {
        private readonly DatabaseConnection _db;
        
        public  BestellungRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Standart Methoden ===

        // Einzelne Bestellung Laden
        public Bestellung GetByID(int id)
        {
            string sql = $@"SELECT * FROM bestellung WHERE bestellungsid = {id}";

            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0) return null;
            
            return MapRowToBestellung(table.Rows[0]);
        }
        
          
        // Bestellposition mit belegungsid laden
        public List<Bestellung> GetByBelegungsId(int belegungsId)
        {
            string sql = $"SELECT * FROM bestellung WHERE belegungid = {belegungsId}";
            
            DataTable table = _db.ExecuteQuery(sql);
            if (table.Rows.Count == 0) return null;
            
            return MapTableToList(table);
        }
        
        // Neue Bestellung Anlegen und ID zurückgeben
        public int Insert(Bestellung bestellung)
        {
            string sql = $@"INSERT INTO bestellung (zeitpunkt, belegungid, personalnr)
                            VALUES ('{bestellung.Zeitpunkt:yyyy-MM-dd}', '{bestellung.Belegungid}', '{bestellung.Personalnr}');
                            SELECT LAST_INSERT_ID();";
            
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]);
        }
        
        //Bestellung Aktualisieren
        public void Update(Bestellung bestellung)
        {
            string sql = $@"UPDATE bestellung SET
                            bestellungsid = '{bestellung.Belegungid}',
                            zeitpunkt = '{bestellung.Zeitpunkt}',
                            belegungid = '{bestellung.Belegungid}',
                            personalnr = '{bestellung.Personalnr}';";
            
            _db.ExecuteNonQuery(sql);
        }
        
        // Alle Bestellungen einer Tischbelegung laden
        public List<Bestellung> GetByBelegungId(int belegungId)
        {
            string sql = $"SELECT * FROM bestellung WHERE belegungid = {belegungId}";
            return MapTableToList(_db.ExecuteQuery(sql));
        }
        
        // Überprüfe, ob Bestellung bereits exestiert
        public bool ExistsByBelegungId(int id)
        {
            string sql = $"SELECT COUNT(*) FROM bestellung WHERE belegungid = {id}";
            
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]) > 0;
        }
        
        // === Join-Methode ===
        
        // Lade Bestellung mit Details
        public List<BestellungDetails> GetBestellungMitDetails(int belegungId)
        {
            string sql = $@"SELECT b.bestellungsid, b.zeitpunkt,
                           s.bezeichnung AS speisename,
                           bp.menge, bp.einzelpreis
                    FROM bestellung b
                    JOIN bestellposition bp ON b.bestellungsid = bp.bestellungid
                    JOIN speise s           ON bp.speiseid    = s.speiseid
                    WHERE b.belegungid = {belegungId}
                    ORDER BY b.zeitpunkt";
            DataTable table = _db.ExecuteQuery(sql);
            var liste = new List<BestellungDetails>();
            foreach (DataRow row in table.Rows)
                liste.Add(new BestellungDetails
                {
                    BestellungId = (int)row["bestellungid"],
                    Zeitpunkt    = (DateTime)row["zeitpunkt"],
                    Speisename   = row["speisename"].ToString(),
                    Menge        = (int)row["menge"],
                    Einzelpreis  = (decimal)row["einzelpreis"]
                });
            return liste;
        }
        
        
        // === HILFSMETHODEN (Private) ===
        
        // Konvertiert eine DataRow in ein Gast-Objekt
        private Bestellung MapRowToBestellung(DataRow row)
        {
            return new Bestellung
            {
                Bestellungid = (int)row["Bestellungid"],
                Zeitpunkt = (DateTime)row["Zeitpunkt"],
                Belegungid = (int)row["Belegungid"] ,
                Personalnr = (int)row["Personalnr"],
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Bestellung> MapTableToList(DataTable table)
        {
            List<Bestellung> liste = new List<Bestellung>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToBestellung(row));
            }
            
            return liste;
        }
    }
}
