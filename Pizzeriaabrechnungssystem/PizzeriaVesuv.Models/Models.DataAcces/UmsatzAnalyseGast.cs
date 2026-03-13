namespace PizzeriaVesuv.Models.Models.DataAcces
{
    public class UmsatzAnalyseGast
    {
        public int RechnungId       { get; set; }
        public string Mitarbeitername { get; set; }
        public int TischNr          { get; set; }
        public decimal Gesamtbetrag { get; set; } 
    }
}