using MySqlConnector;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models.DataAcces;
using PizzeriaVesuv.Models.Models_DataAcces;
using System;
using System.Collections.Generic;
using System.Data;

namespace PizzeriaVesuv.DataAcces.Repositories
{
    public class RechnungRepository
    {
        private readonly DatabaseConnection _db;
        
        public  RechnungRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // === Standart Methoden ===
        
        // Einzelne Rechnung Laden
        public Rechnung GetByID(int id)
        {
            string sql = $@"SELECT * FROM Rechnung WHERE Rechnungid = {id}";

            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0) return null;
            return MapRowToRechnung(table.Rows[0]);
        }
        
        // Alle Rechnungen Laden
        public List<Rechnung> GetAll()
        {
            string sql = $@"SELECT * FROM Rechnung";
            
            DataTable table = _db.ExecuteQuery(sql);
            return MapTableToList(table);   
        } 
        
        // Neue Rechnung anlegen
        public int Insert(Rechnung rechnung)
        {
            string sql = $@"INSERT INTO rechnung (rechnungsdatum, gesamtbetrag, belegungid)
                            VALUES ('{rechnung.Rechnungsdatum:yyyy-MM-dd}', @gesamtbetrag, '{rechnung.Belegungid}');
                            SELECT LAST_INSERT_ID();";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@gesamtbetrag", rechnung.Gesamtbetrag)
            };

            DataTable table = _db.ExecuteQuery(sql, parameters);
            return Convert.ToInt32(table.Rows[0][0]);
        }

        // Rechnungsuebersicht per rechnungid

        public RechnungDetails GetRechnungsuebersichtByrechnungid(int id)
        {
            string sql = $@"SELECT
                                r.rechnungid,
                                g.gastid,
                                CONCAT(g.vorname, ' ', g.nachname)   AS gast,
                                t.tischnr,
                                r.rechnungsdatum,
                                tb.slot,
                                CONCAT(m.vorname, ' ', m.nachname)   AS mitarbeiter,
                                r.gesamtbetrag
                            FROM rechnung r
                            JOIN tischbelegung  tb ON r.belegungid   = tb.belegungid
                            JOIN gast            g ON tb.gastid      = g.gastid
                            JOIN tisch           t ON tb.tischnr     = t.tischnr
                            JOIN mitarbeiter     m ON tb.personalnr  = m.personalnr
                            WHERE r.rechnungid = {id};  ";

            DataTable table = _db.ExecuteQuery(sql);
            
            if (table.Rows.Count == 0)
                return null;
            
            return MapRowToRechnungDetails(table.Rows[0]);

        }
        
        // Alle Rechnungen mit Details Laden
        public List<RechnungDetails> GetAlleRechnungenMitDetails()
        {
            string sql = @"SELECT
                       r.rechnungid,
                       g.gastid,
                       CONCAT(g.vorname, ' ', g.nachname) AS gast,
                       t.tischnr,
                       r.rechnungsdatum,
                       r.gesamtbetrag,
                       tb.slot,
                       CONCAT(m.vorname, ' ', m.nachname) AS mitarbeiter
                   FROM rechnung r
                   JOIN tischbelegung tb ON r.belegungid  = tb.belegungid
                   JOIN gast           g ON tb.gastid     = g.gastid
                   JOIN tisch          t ON tb.tischnr    = t.tischnr
                   JOIN mitarbeiter    m ON tb.personalnr = m.personalnr";

            DataTable table = _db.ExecuteQuery(sql);
            List<RechnungDetails> liste = new List<RechnungDetails>();

            foreach (DataRow row in table.Rows)
                liste.Add(MapRowToRechnungDetails(row));

            return liste;
        }
        


        // === HILFSMETHODEN (Private) ===

        // Konvertiert eine DataRow in ein Rechnung-Objekt
        private Rechnung MapRowToRechnung(DataRow row)
        {
            return new Rechnung
            {
                Rechnungid = (int)row["Rechnungid"],
                Rechnungsdatum = (DateTime)row["Rechnungdatum"],
                Gesamtbetrag = (decimal)row["Gesamtbetrag"],
                Belegungid = (int)row["Belegungid"]
            };
        }
        
        // Konvertiert eine DataTable in eine List<Gast>
        private List<Rechnung> MapTableToList(DataTable table)
        {
            List<Rechnung> liste = new List<Rechnung>();
            
            foreach (DataRow row in table.Rows)
            {
                liste.Add(MapRowToRechnung(row));
            }
            
            return liste;
        }

        // Konvertiert eine DataRow in ein RechnungDetails-Objekt 
        private RechnungDetails MapRowToRechnungDetails(DataRow row)
        {
            return new RechnungDetails
            {
                RechnungId    = Convert.ToInt32(row["rechnungid"]),
                Rechnungsdatum = Convert.ToDateTime(row["rechnungsdatum"]),
                Gesamtbetrag  = Convert.ToDecimal(row["gesamtbetrag"]),
                Slot          = Convert.ToInt32(row["slot"]),
                GastId        = Convert.ToInt32(row["gastid"]),
                GastName      = row["gast"].ToString(),       
                TischNr       = Convert.ToInt32(row["tischnr"]),
                Mitarbeiter   = row["mitarbeiter"].ToString() 
            };
        }
    }
}