using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using PizzeriaVesuv.Entities;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class ReservierungRepository
    {
        private readonly DatabaseConnection _db;

        public ReservierungRepository()
        {
            _db = new DatabaseConnection();
        }

        // === Standard Methoden ===

        // Einzelne Reservierung laden
        public Reservierung GetById(int reservierungsid)
        {
            string sql = $"SELECT * FROM reservierung WHERE reservierungsid = {reservierungsid}";
            DataTable table = _db.ExecuteQuery(sql);

            if (table.Rows.Count == 0) return null;
            return MapRowToReservierung(table.Rows[0]);
        }

        // Reservierungen laden mit datum
        public List<Reservierung> GetBydate(DateTime date)
        {
            string sql = $"SELECT * FROM reservierung WHERE datum = '{date:yyyy-MM-dd}' ORDER BY datum DESC, slot";
            DataTable table = _db.ExecuteQuery(sql);

            if (table.Rows.Count == 0) return new List<Reservierung>();
            return MapTableToList(table);
        }
        
        // Alle Reservierungen
        public List<Reservierung> GetAll()
        {
            string sql = "SELECT * FROM reservierung ORDER BY datum DESC, slot";
            DataTable table = _db.ExecuteQuery(sql);

            return MapTableToList(table);
        }

        // Offene Reservierungen
        public List<Reservierung> GetOffene()
        {
            string sql = "SELECT * FROM reservierung WHERE reservierungsstatus = 'Offen' ORDER BY datum DESC, slot";
            DataTable table = _db.ExecuteQuery(sql);

            return MapTableToList(table);
        }

        // Bestätigte Resservierungen
        public List<Reservierung> GetBestätigte()
        {
            string sql = "SELECT * FROM reservierung WHERE reservierungsstatus = 'Bestätigt' ORDER BY datum DESC, slot";
            DataTable table = _db.ExecuteQuery(sql);

            return MapTableToList(table);
        }

        // Stonierte Resservierungen
        public List<Reservierung> GetStonierte()
        {
            string sql = "SELECT * FROM reservierung WHERE reservierungsstatus = 'Storniert' ORDER BY datum DESC, slot";
            DataTable table = _db.ExecuteQuery(sql);

            return MapTableToList(table);
        }

        // Neue Resservierung anlegen
        public int Insert(Reservierung reservierung)
        {
            string sql = $@"INSERT INTO reservierung
                            (datum, slot, personenanzahl, reservierungsstatus, gastid, tischnr)
                            VALUES ('{reservierung.Datum:yyyy-MM-dd}', '{reservierung.Slot}', '{reservierung.Personenanzahl}', '{reservierung.Status}', '{reservierung.Gastid}', '{reservierung.TischNr}');
                            SELECT LAST_INSERT_ID();";
            DataTable table = _db.ExecuteQuery(sql);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // Reservierung aktualisieren
        public void Update(Reservierung reservierung)
        {
            string sql = $@"UPDATE reservierung
                            SET datum = '{reservierung.Datum:yyyy-MM-dd}',
                                slot = {reservierung.Slot},
                                personenanzahl = {reservierung.Personenanzahl},
                                reservierungsstatus = '{reservierung.Status}',
                                gastid = {reservierung.Gastid},
                                tischnr = {reservierung.TischNr}
                            WHERE reservierungsid = {reservierung.Reservierungsid}";
            _db.ExecuteNonQuery(sql);
        }

        // Resservierungs Status auf Offen Setzen
        public void Statusoffen(int reservierungsid)
        {
            string sql = $"UPDATE reservierung SET reservierungsstatus = 'Offen' WHERE reservierungsid = {reservierungsid}";
            
            _db.ExecuteNonQuery(sql);
        }
        
        // Resservierungs Status auf Bestätigt Setzen
        public void Statusbestätigt(int reservierungsid)
        {
            string sql = $"UPDATE reservierung SET reservierungsstatus = 'Bestätigt' WHERE reservierungsid = {reservierungsid}";
            
            _db.ExecuteNonQuery(sql);
        }
        
        //1 Resservierungs Status auf Storniert Setzen
        public void Statusstorniert(int reservierungsid)
        {
            string sql = $"UPDATE reservierung SET reservierungsstatus = 'Storniert' WHERE reservierungsid = {reservierungsid}";
            
            _db.ExecuteNonQuery(sql);
        }
        
        // Prüft ob eine resservierung vorhanden ist
        public bool IsTischVerfuegbar(int tischNr, DateTime datum, int slot, int? ausnahmeReservierungsId = null)
        {
            int ausnahmeId = ausnahmeReservierungsId ?? -1;

            string sql = $@"SELECT COUNT(*) FROM reservierung 
                    WHERE tischnr = {tischNr} 
                    AND datum = '{datum:yyyy-MM-dd}' 
                    AND slot = {slot}
                    AND reservierungsstatus != 'Storniert' 
                    AND reservierungsid != {ausnahmeId};";
            DataTable table = _db.ExecuteQuery(sql);

            return Convert.ToInt32(table.Rows[0][0]) == 0;
        }

        

        
        // === HILFSMETHODEN (Private) ===
        
        // Konvertiert eine DataRow in ein Gast-Objekt
        private Reservierung MapRowToReservierung(DataRow row)
        {
            return new Reservierung
            {
                Reservierungsid = (int)row["reservierungsid"],
                Datum = (DateTime)row["datum"],
                Slot = (int)row["slot"],
                Personenanzahl =  (int)row["personenanzahl"],
                Status = row["reservierungsstatus"].ToString(),
                Gastid =  (int)row["gastid"],
                TischNr =   (int)row["tischnr"], 
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Reservierung> MapTableToList(DataTable table)
        {
            List<Reservierung> liste = new List<Reservierung>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToReservierung(row));
            }
            
            return liste;
        }
        

        
    }
}

