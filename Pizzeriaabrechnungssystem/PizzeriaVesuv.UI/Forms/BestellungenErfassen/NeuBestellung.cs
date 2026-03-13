using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using Pizzeriaabrechnungssystem;
using Pizzeriaabrechnungssystem.Forms.Tische;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class NeuBestellung : UserControl
    {
        private readonly BestellungService _bestellungService;
        private readonly SpeiseService _speiseService;
        private readonly int _belegungsid;
        private readonly int _personalnr;

        public NeuBestellung(int belegungId, int personalnr, string gastName = "")
        {
            InitializeComponent();
            _belegungsid = belegungId; 
            _personalnr = personalnr; 
            _speiseService = new SpeiseService();
            _bestellungService = new BestellungService();
            lblGast.Text = gastName;
            this.Load         += NeuBestellung_Load;
        }
        
        private void NeuBestellung_Load(object sender, EventArgs e)
        {
            SpeiseLaden();
        }

// ===Service-Aufruf: Lädt alle Speisen aus der BusinessLogic ===
        public void SpeiseLaden()
        {
            flowPanelSpeisen.Controls.Clear();
            List<Speise> speisen = _speiseService.GetAlleSpeisen(); // BLL → DAL → DB
            ListToSpeisekarte(speisen);
        }

// === Hilfsmethode: Liste in Panels umwandeln ===
        public void ListToSpeisekarte(List<Speise> speiseliste)
        {
            foreach (Speise speise in speiseliste)
            {
                CreatePanel(speise);
            }
        }

// ===Panel für eine Speise erstellen ===
        public void CreatePanel(Speise speise)
        {
            int panelBreite = flowPanelSpeisen.Width - 25;

            
// Speise-ID als String für eindeutige Control-Namen
            string speiseIdStr = speise.Speiseid.ToString();

            int bereitseMenge = 0;
  
            Panel speisenPanel = new Panel
            {
                Width = flowPanelSpeisen.Width - 20,
                Height = 120,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = Convert.ToDouble(speise.Preis)
            };
            
            Label lblID = new Label
            {
                Text = "ID: " + speise.Speiseid,
                Font = new Font("MS Reference Sans Serif", 9, FontStyle.Regular),
                Location = new Point(12, 6),
                Size = new Size(100, 19)
            };

            Label lblMenübezeichnung = new Label
            {
                Text = speise.Bezeichnung,
                Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                Location = new Point(11, 28),
                Size = new Size(276, 24)
            };

            Label lblBeschreibung = new Label
            {
                Text = "Beschreibung: " + speise.Beschreibung,
                Font = new Font("MS Reference Sans Serif", 9, FontStyle.Regular),
                Location = new Point(11, 57),
                Size = new Size(350, 21)
            };

            Label lblPreis = new Label
            {
                Text = speise.Preis + " Euro",
                Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                Location = new Point(panelBreite - 277, 10),
                Size = new Size(103, 24),
                Name = "lblPreis" + speiseIdStr // FIX 3: ID-Suffix für Eindeutigkeit
            };

            Label lblBereits = new Label
            {
                Text = bereitseMenge > 0 ? "✓ Bereits bestellt: " + bereitseMenge : "",
                Font = new Font("MS Reference Sans Serif", 9, FontStyle.Italic),
                ForeColor = Color.Green,
                Location = new Point(panelBreite - 277, 35),
                Size = new Size(170, 18),
                Name = "lblBereits" + speiseIdStr
            };
            
// BtnPlus/Minus_Click sucht per Tag nach "lblMenge" + id
            Button btnMinus = new Button
            {
                Text = "-",
                Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                Location = new Point(panelBreite - 172, 60),
                Size = new Size(37, 29),
                Tag = speiseIdStr, // <── war vorher Gast-ID → Label nie gefunden
                BackColor = SystemColors.ControlLight
            };
            btnMinus.Click += BtnMinus_Click;
            
            Label lblMenge = new Label
            {
                Text = "0",
                Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(panelBreite - 133, 63),
                Size = new Size(32, 26),
                Name = "lblMenge" + speiseIdStr // <── war "lblMenge" ohne ID-Suffix
            };

            Button btnPlus = new Button
            {
                Text = "+",
                Font = new Font("MS Reference Sans Serif", 12, FontStyle.Regular),
                Location = new Point(panelBreite - 98, 60),
                Size = new Size(37, 29),
                Tag = speiseIdStr, // <── war vorher Gast-ID
                BackColor = SystemColors.ControlLight
            };
            btnPlus.Click += BtnPlus_Click;

            speisenPanel.Controls.Add(lblID);
            speisenPanel.Controls.Add(lblMenübezeichnung);
            speisenPanel.Controls.Add(lblBeschreibung);
            speisenPanel.Controls.Add(lblPreis);
            speisenPanel.Controls.Add(lblBereits);
            speisenPanel.Controls.Add(btnMinus); 
            speisenPanel.Controls.Add(lblMenge); 
            speisenPanel.Controls.Add(btnPlus); 

            flowPanelSpeisen.Controls.Add(speisenPanel);
        }

// === Plus-Button: Menge erhöhen ===
        private void BtnPlus_Click(object sender, EventArgs e)
        {
            string id = (sender as Button).Tag.ToString();

            foreach (Control bereich in flowPanelSpeisen.Controls)
            foreach (Control feld in bereich.Controls)
                if (feld.Name == "lblMenge" + id)
                    feld.Text = (int.Parse(feld.Text) + 1).ToString();

            GesamtpreisAnzeigen();
        }

// === Minus-Button: Menge verringern (min. 0) ===
        private void BtnMinus_Click(object sender, EventArgs e)
        {
            string id = (sender as Button).Tag.ToString();

            foreach (Control bereich in flowPanelSpeisen.Controls)
            foreach (Control feld in bereich.Controls)
                if (feld.Name == "lblMenge" + id)
                {
                    int menge = int.Parse(feld.Text);
                    if (menge > 0)
                        feld.Text = (menge - 1).ToString();
                }

            GesamtpreisAnzeigen();
        }

// === Gesamtpreis aus allen Panels berechnen ===
        private void GesamtpreisAnzeigen()
        {
// Aktuelle Mengen aus den Panels einlesen
            var positionen = MengenAusPanelsLesen(); // gibt List<Bestellposition> zurück

// Berechnung: Service aufrufen
            double gesamt = _bestellungService.GesamtpreisBerechnen(positionen);

            lblGesamtPreis.Text = "Gesamtpreis: " + gesamt.ToString("F2") + " Euro";
        }

// === Liest aktuelle Mengen aus den Panels und gibt Bestellpositionen zurück ===
        private List<Bestellposition> MengenAusPanelsLesen()
        {
            List<Bestellposition> positionen = new List<Bestellposition>();

            foreach (Control bereich in flowPanelSpeisen.Controls)
            {
                if (bereich.Tag == null) continue;
                double preis = Convert.ToDouble(bereich.Tag);

                foreach (Control feld in bereich.Controls)
                {
                    if (feld.Name.StartsWith("lblMenge"))
                    {
                        int menge = int.Parse(feld.Text);

                        if (menge > 0) // nur Positionen mit tatsächlicher Menge übergeben
                        {
// SpeiseId aus dem Label-Namen extrahieren ("lblMenge7" → 7)
                            int speiseId = int.Parse(feld.Name.Replace("lblMenge", ""));

                            positionen.Add(new Bestellposition
                            {
                                Speiseid = speiseId,
                                Menge = menge,
                                Einzelpreis = (decimal)preis
                            });
                        }
                    }
                }
            }

            return positionen;
        }


// === Navigation ===
        private void btnZurück_Click(object sender, EventArgs e)
        {
            (this.FindForm() as Main)?.LoadControl(new Tischübersicht());
        }

        private void btnBestellen_Click_1(object sender, EventArgs e)
        {
            try
            {
                List<Bestellposition> positionen = MengenAusPanelsLesen();
                _bestellungService.NeueBestellung(_belegungsid, _personalnr, positionen);
                MessageBox.Show("Bestellung gespeichert!", "Erfolg",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                (this.FindForm() as Main)?.LoadControl(new Tischübersicht());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

