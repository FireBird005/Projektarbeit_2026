namespace PizzeriaVesuv.Models.Models.DataAcces
{
    public class UmsatzAnalyseMitarbeiter
    {
        public int RechnungId       { get; set; }
        public string Gastname      { get; set; }
        public int TischNr          { get; set; }
        public decimal Gesamtbetrag { get; set; }
    }
}