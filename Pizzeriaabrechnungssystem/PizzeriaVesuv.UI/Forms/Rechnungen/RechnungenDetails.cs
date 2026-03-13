using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models;
using PizzeriaVesuv.Models.Models.DataAcces;

namespace Pizzeriaabrechnungssystem.Forms.Rechnungen
{
    public partial class RechnungenDetails : UserControl
    {
        private readonly int _id;
        private readonly RechnungService _rechnungService;
        public RechnungenDetails(string id)
        {
            _rechnungService = new RechnungService();
            _id = int.Parse(id);
            InitializeComponent();

            RechnungenDetails_Load();
            
        }

        private void RechnungenDetails_Load()
        {
            ListToBestellpositionDetails(_rechnungService.GetAllBestellpositionenbyrechnungsID(_id));
            
            // Load RechnungDetails
            RechnungDetails rechnungDetails = _rechnungService.GetRechnungDetails(_id);
            
            // Befüllt Label
            lblrechnungid.Text = rechnungDetails.RechnungId.ToString();
            lblgast.Text = rechnungDetails.GastName;
            lbltischid.Text = rechnungDetails.TischNr.ToString();
            lbldatum.Text = rechnungDetails.Rechnungsdatum.ToString("dd/MM/yyyy");
            lblslot.Text = rechnungDetails.Slot.ToString();
            lblMitarbeiter.Text = rechnungDetails.Mitarbeiter;
            lblgesamtpreis.Text = rechnungDetails.Gesamtbetrag.ToString();
        }
  

        private void btnZurück_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new Rechnungen());
            }
        }
        
        
        
        // === Hilfsmethoden === 
        
        // Konvertiert eine Liste in einzelne Speise-Objekte
        public void ListToBestellpositionDetails(List<BestellpositionDetails> bestellpositionliste)
        {
            foreach (BestellpositionDetails bestellpositionDetails in bestellpositionliste)
            {
                CreatePanel(bestellpositionDetails);
            }
        }
        
        // Erstellen der panels
                 public void CreatePanel(BestellpositionDetails bestellpositionDetails)
                 {
                     // neues panel für die Bestellposition erstellen
                     Panel speisenPanel = new Panel
                     {
                         Width = flowBestellungen.Width - 20,
                         Height = 110,
                         BorderStyle = BorderStyle.FixedSingle,
                         Padding = new Padding(5)
                     };
         
                     // label für die ID
                     Label lblID = new Label
                     {
                         Text = "ID: " + bestellpositionDetails.BestellposId,
                         Font = new Font("MS Reference Sans Serif", 10, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // label für die menübezeichnung
                     Label lblMenübezeichnung = new Label
                     {
                         Text = bestellpositionDetails.Bezeichnung,
                         Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // Label für die Preise
                     Label lblPreis = new Label
                     {
                         Text = "Preis: " + bestellpositionDetails.Einzelpreis + " €",
                         Font = new Font("MS Reference Sans Serif", 10, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
                     
                     // Label für die Menge
                     Label lblMenge = new Label
                     {
                         Text = "Menge: " + bestellpositionDetails.Menge,
                         Font = new Font("MS Reference Sans Serif", 9, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // Alle labels zum panel hinzufügen
                     speisenPanel.Controls.Add(lblMenge);
                     speisenPanel.Controls.Add(lblMenübezeichnung);
                     speisenPanel.Controls.Add(lblPreis);
                     speisenPanel.Controls.Add(lblID);
         
                     // Speisen anzeigen
                     flowBestellungen.Controls.Add(speisenPanel);
         
                 }

    }
}