using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class ReservierungBearbeiten : UserControl
    {
        private readonly ReservierungService _reservierungsService;
        private readonly TischService _tischService;
        private readonly GastService _gastService;
        private readonly int _gastId; 

        public ReservierungBearbeiten(string id, int gastid, string datum, string status, string slot, string tisch, string personenanzahl)
        {
            _reservierungsService = new ReservierungService();
            _tischService = new TischService();
            _gastService = new GastService();
            _gastId = gastid;
            InitializeComponent();

            lblReservierungID.Text = id;
            lblResGast.Text = _gastService.GetVorAndNachnameById(gastid);
            dtpDatum.Text = datum;
            cmbStatus.Text = status;
            cmbSlot.Text = slot;
            cmbTisch.Text = tisch;
            numberpersonenanzahl.Value = int.Parse(personenanzahl);
            
        }

        private void ReservierungStatus_Load(object sender, EventArgs e)
        {
            TischDropdownAktualisieren();
            
            // Slot Dropdown Befüllen
            cmbSlot.Items.Add(new SlotItem { Wert = 1, Anzeige = "Slot 1 (11:00 - 13:00)" });
            cmbSlot.Items.Add(new SlotItem { Wert = 2, Anzeige = "Slot 2 (13:00 - 15:00)" });
            cmbSlot.Items.Add(new SlotItem { Wert = 3, Anzeige = "Slot 3 (17:00 - 19:00)" });
            cmbSlot.Items.Add(new SlotItem { Wert = 4, Anzeige = "Slot 4 (19:00 - 21:00)" });

            cmbSlot.SelectedIndex = 0;

            // Status Dropdown befüllen
            cmbStatus.Items.Add(new StatusItem { Wert = "Offen", Anzeige = "Offen" });
            cmbStatus.Items.Add(new StatusItem { Wert = "Bestätigt", Anzeige = "Bestätigt" });
            cmbStatus.Items.Add(new StatusItem { Wert = "Storniert", Anzeige = "Storniert" });

            cmbStatus.SelectedIndex = 0;
        }

        private void btnResAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new global::Pizzeriaabrechnungssystem.NeueReservierungen());
            }
        }

        private void btnResSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                var gewählterSlot = (SlotItem)cmbSlot.SelectedItem;
                var gewählterStatus = (StatusItem)cmbStatus.SelectedItem;
                var gewählterTisch = (Tisch)cmbTisch.SelectedItem;

                _reservierungsService.UpdateReservierung(new Reservierung
                {
                    Reservierungsid = int.Parse(lblReservierungID.Text),
                    Datum = dtpDatum.Value.Date,
                    Slot = gewählterSlot.Wert,
                    Personenanzahl = (int)numberpersonenanzahl.Value,
                    Status = gewählterStatus.Anzeige,
                    Gastid = _gastId,
                    TischNr = gewählterTisch.Tischnr
                });
                Main main = this.FindForm() as Main;
                if (main != null)
                {

                    main.LoadControl(new global::Pizzeriaabrechnungssystem.NeueReservierungen());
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
        
        // === HILFSMETHODEN (Private) ===
        private class SlotItem
        {
            public int Wert { get; set; }
            public string Anzeige { get; set; }
            public override string ToString() => Anzeige;
        }

        private class StatusItem
        {
            public string Wert { get; set; }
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

                // Dropdown neu befüllen
                var tische = _tischService.GetGeeigneteTische(personenanzahl);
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
    }
}
