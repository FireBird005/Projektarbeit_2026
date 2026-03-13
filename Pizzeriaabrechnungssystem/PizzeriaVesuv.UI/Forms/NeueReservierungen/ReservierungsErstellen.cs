using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.NeueReservierungen;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.NeueReservierungen
{
    
    public partial class ReservierungsErstellen : UserControl
    {
        private readonly ReservierungService _reservierungsService;
        private readonly TischService _tischService;
        private readonly GastService _gastService;
        private readonly int _gastId; 
        
        public ReservierungsErstellen(int gastid)
        {
            _reservierungsService = new ReservierungService();
            _tischService = new TischService();
            _gastService = new GastService();
            _gastId = gastid;
            InitializeComponent();
        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new ReservierungAdd());
            }
        }

        private void btnResSpeichern_Click(object sender, EventArgs e)
        {
           try
            {
                var gewählterSlot = (SlotItem)cmbSlot.SelectedItem;
                var gewählterTisch = (Tisch)cmbTisch.SelectedItem;

                int resid = _reservierungsService.InsertReservierung(new Reservierung
                {
                    Datum = dtpDatum.Value.Date,
                    Slot = gewählterSlot.Wert,
                    Personenanzahl = (int)numberpersonenanzahl.Value,
                    Gastid = _gastId,
                    TischNr = gewählterTisch.Tischnr
                });
                
                MessageBox.Show($"Neue Reservierung wurde mit der ID {resid} erfolgreich für das Datum {dtpDatum.Value.Date:yyyy-MM-dd} angelegt","Erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Main main = this.FindForm() as Main;
                if (main != null)
                {

                    main.LoadControl(new Pizzeriaabrechnungssystem.NeueReservierungen());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
        }
        
        private void numberpersonenanzahl_ValueChanged(object sender, EventArgs e)
        {
            TischDropdownAktualisieren();
        }
        
        private void ReservierungsErstellen_Load(object sender, EventArgs e)
        {
            lblResGast.Text = _gastService.GetVorAndNachnameById(_gastId);
            
            TischDropdownAktualisieren();
            
            // Slot Dropdown Befüllen
            cmbSlot.Items.Add(new SlotItem { Wert = 1, Anzeige = "Slot 1 (11:00 - 13:00)" });
            cmbSlot.Items.Add(new SlotItem { Wert = 2, Anzeige = "Slot 2 (13:00 - 15:00)" });
            cmbSlot.Items.Add(new SlotItem { Wert = 3, Anzeige = "Slot 3 (17:00 - 19:00)" });
            cmbSlot.Items.Add(new SlotItem { Wert = 4, Anzeige = "Slot 4 (19:00 - 21:00)" });

            cmbSlot.SelectedIndex = 0;
            
        }
        
        // === HILFSMETHODEN (Private) ===
        private class SlotItem
        {
            public int Wert { get; set; }
            public string Anzeige { get; set; }
            public override string ToString() => Anzeige;
        }
        

        private void TischDropdownAktualisieren()
        {
            try
            {
                int personenanzahl = (int)numberpersonenanzahl.Value;

                // Aktuell gewählten Tisch merken
                var vorherTisch = cmbTisch.SelectedItem as Tisch;
                var gewähltesdatum = dtpDatum.Value.Date;
                var gewählterSlot = (cmbSlot.SelectedItem as SlotItem)?.Wert ?? 1;

                // Dropdown neu befüllen
                var tische = _tischService.GetGeeigneteTische(personenanzahl);
                if (tische == null || tische.Count == 0)
                {
                    cmbTisch.DataSource = null;
                    cmbTisch.Items.Clear();
                    btnResSpeichern.Enabled = false;

                    MessageBox.Show(
                        $"Es sind keine freien Tische für {personenanzahl} Person(en) am " +
                        $"{gewähltesdatum:dd.MM.yyyy} (Slot {gewählterSlot}) verfügbar.\n" +
                        "Bitte ändern Sie Datum, Slot oder Personenanzahl.",
                        "Kein Tisch verfügbar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                btnResSpeichern.Enabled = true;
                cmbTisch.DataSource = tische;
                cmbTisch.DisplayMember = nameof(Tisch.Anzeige);
                cmbTisch.ValueMember = nameof(Tisch.Tischnr);

                // Vorherigen Tisch wieder wählen, falls er noch passt
                if (vorherTisch != null)
                {
                    var nochVorhanden = tische.Find(t => t.Tischnr == vorherTisch.Tischnr);
                    if (nochVorhanden != null)
                        cmbTisch.SelectedItem = nochVorhanden;
                    // sonst bleibt automatisch der erste Tisch gewählt
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmbSlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            TischDropdownAktualisieren();
        }

        private void dtpDatum_ValueChanged(object sender, EventArgs e)
        {
            TischDropdownAktualisieren();
        }
    }
}
