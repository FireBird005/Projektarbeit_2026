using System;
using System.Collections.Generic;
using System.Data;
using PizzeriaVesuv.DataAcces;
using PizzeriaVesuv.Models;
using PizzeriaVesuv.Models.Models.DataAcces;

namespace PizzeriaVesuv.DataAccess.Repositories
{
    public class UmsatzRepository
    {
        private readonly DatabaseConnection _db;

        public UmsatzRepository()
        {
            _db = new DatabaseConnection();
        }
        
        // UMSATZ NACH GAST
        public List<UmsatzAnalyseGast> GetUmsatzByGast(int gastId, DateTime startDatum, DateTime endDatum)
        {
            string sql = $@"
                SELECT
                    r.rechnungid,
                    CONCAT(m.vorname, ' ', m.nachname) AS mitarbeitername,
                    tb.tischnr,
                    r.gesamtbetrag
                FROM rechnung r
                JOIN tischbelegung tb ON r.belegungid = tb.belegungid
                JOIN mitarbeiter m   ON tb.personalnr = m.personalnr
                WHERE tb.gastid = {gastId}
                  AND tb.datum BETWEEN '{endDatum:yyyy-MM-dd}' AND '{startDatum:yyyy-MM-dd}'
                ORDER BY r.rechnungsdatum DESC";

            DataTable table = _db.ExecuteQuery(sql);

            List<UmsatzAnalyseGast> liste = new List<UmsatzAnalyseGast>();
            foreach (DataRow row in table.Rows)
            {
                liste.Add(new UmsatzAnalyseGast
                {
                    RechnungId        = (int)row["rechnungid"],
                    Mitarbeitername   = row["mitarbeitername"].ToString(),
                    TischNr           = (int)row["tischnr"],
                    Gesamtbetrag      = (decimal)row["gesamtbetrag"]
                });
            }
            return liste;
        }
        
        // UMSATZ NACH MITARBEITER
        public List<UmsatzAnalyseMitarbeiter> GetUmsatzByMitarbeiter(int personalnr, DateTime startDatum, DateTime endDatum)
        {
            string sql = $@"
                SELECT
                    r.rechnungid,
                    CONCAT(g.vorname, ' ', g.nachname) AS gastname,
                    tb.tischnr,
                    r.gesamtbetrag
                FROM rechnung r
                JOIN tischbelegung tb ON r.belegungid = tb.belegungid
                JOIN gast g           ON tb.gastid    = g.gastid
                WHERE tb.personalnr = {personalnr}
                  AND tb.datum BETWEEN '{endDatum:yyyy-MM-dd}' AND '{startDatum:yyyy-MM-dd}'
                ORDER BY r.rechnungsdatum DESC";

            DataTable table = _db.ExecuteQuery(sql);

            List<UmsatzAnalyseMitarbeiter> liste = new List<UmsatzAnalyseMitarbeiter>();
            foreach (DataRow row in table.Rows)
            {
                liste.Add(new UmsatzAnalyseMitarbeiter
                {
                    RechnungId    = (int)row["rechnungid"],
                    Gastname      = row["gastname"].ToString(),
                    TischNr       = (int)row["tischnr"],
                    Gesamtbetrag  = (decimal)row["gesamtbetrag"]
                });
            }
            return liste;
        }
        
        // UMSATZ NACH TISCH
        public List<UmsatzAnalyseTisch> GetUmsatzByTisch(int tischnr, DateTime startDatum, DateTime endDatum)
        {
            string sql = $@"
                SELECT
                    r.rechnungid,
                    CONCAT(g.vorname, ' ', g.nachname) AS gastname,
                    CONCAT(m.vorname, ' ', m.nachname) AS mitarbeitername,
                    r.gesamtbetrag
                FROM rechnung r
                JOIN tischbelegung tb ON r.belegungid = tb.belegungid
                JOIN gast g           ON tb.gastid    = g.gastid
                JOIN mitarbeiter m    ON tb.personalnr = m.personalnr
                WHERE tb.tischnr = {tischnr}
                  AND tb.datum BETWEEN '{endDatum:yyyy-MM-dd}' AND '{startDatum:yyyy-MM-dd}'
                ORDER BY r.rechnungsdatum DESC";

            DataTable table = _db.ExecuteQuery(sql);

            List<UmsatzAnalyseTisch> liste = new List<UmsatzAnalyseTisch>();
            foreach (DataRow row in table.Rows)
            {
                liste.Add(new UmsatzAnalyseTisch
                {
                    RechnungId      = (int)row["rechnungid"],
                    Gastname        = row["gastname"].ToString(),
                    Mitarbeitername = row["mitarbeitername"].ToString(),
                    Gesamtbetrag    = (decimal)row["gesamtbetrag"]
                });
            }
            return liste;
        }
        
        
        // UMSATZ GESAMT
        public List<UmsatzAnalyseGesamt> GetUmsatzGesamt(DateTime startDatum, DateTime endDatum)
        {
            string sql = $@"
                SELECT
                    r.rechnungid,
                    CONCAT(g.vorname, ' ', g.nachname) AS gastname,
                    CONCAT(m.vorname, ' ', m.nachname) AS mitarbeitername,
                    tb.tischnr,
                    r.gesamtbetrag
                FROM rechnung r
                JOIN tischbelegung tb ON r.belegungid = tb.belegungid
                JOIN gast g           ON tb.gastid    = g.gastid
                JOIN mitarbeiter m    ON tb.personalnr = m.personalnr
                WHERE tb.datum BETWEEN '{endDatum:yyyy-MM-dd}' AND '{startDatum:yyyy-MM-dd}'
                ORDER BY r.rechnungsdatum DESC";
            
            DataTable table = _db.ExecuteQuery(sql);

            List<UmsatzAnalyseGesamt> liste = new List<UmsatzAnalyseGesamt>();
            foreach (DataRow row in table.Rows)
            {
                liste.Add(new UmsatzAnalyseGesamt
                {
                    RechnungId      = (int)row["rechnungid"],
                    Gastname        = row["gastname"].ToString(),
                    Mitarbeitername = row["mitarbeitername"].ToString(),
                    TischNr         = (int)row["tischnr"],
                    Gesamtbetrag    = (decimal)row["gesamtbetrag"]
                });
            }
            return liste;
        }
    }
}
