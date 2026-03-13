using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Speisekarte;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    public partial class Speisekarte : UserControl
    {
        private readonly SpeiseService _speiseService;
        public Speisekarte()
        {
            _speiseService = new SpeiseService();
            InitializeComponent();

        }

        private void SpeisekarteVerwaltung_Load(object sender, EventArgs e)
        {
            try
            {
                ListToSpeisekarte(_speiseService.GetAlleSpeisen());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnBearbeitenSpeis_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;

            if (main != null)
            {
                main.LoadControl(new BearbeitenSpeisekarte());
            }
        }

        private void panelSpeisekarte_Paint(object sender, PaintEventArgs e)
        {

        }
        
        // === Hilfsmethoden === 
        
        // Konvertiert eine Liste in einzelne Speise-Objekte
        public void ListToSpeisekarte(List<Speise> speiseliste)
        {
            foreach (Speise speise in speiseliste)
            {
                CreatePanel(speise);
            }
        }
        
        // Erstellen der panels
                 public void CreatePanel(Speise speise)
                 {
                     // neues panel für die Speise erstellen
                     Panel speisenPanel = new Panel
                     {
                         Width = panelSpeisekarte.Width - 20,
                         Height = 120,
                         BorderStyle = BorderStyle.FixedSingle,
                         Padding = new Padding(5)
                     };
         
                     // label für die ID
                     Label lblID = new Label
                     {
                         Text = "ID: " + speise.Speiseid,
                         Font = new Font("MS Reference Sans Serif", 10, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // label für die menübezeichnung
                     Label lblMenübezeichnung = new Label
                     {
                         Text = speise.Bezeichnung,
                         Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // label für preis
                     Label lblPreis = new Label
                     {
                         Text = speise.Preis.ToString(),
                         Font = new Font("MS Reference Sans Serif", 10, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // label für die beschreibung
                     Label lblBeschreibung = new Label
                     {
                         Text = "Beschreibung: " + speise.Beschreibung,
                         Font = new Font("MS Reference Sans Serif", 9, FontStyle.Regular),
                         Dock = DockStyle.Top
                     };
         
                     // Alle labels zum panel hinzufügen
                     speisenPanel.Controls.Add(lblBeschreibung);
                     speisenPanel.Controls.Add(lblPreis);
                     speisenPanel.Controls.Add(lblMenübezeichnung);
                     speisenPanel.Controls.Add(lblID);
         
                     // Speisen anzeigen
                     panelSpeisekarte.Controls.Add(speisenPanel);
         
                 }
    }
}