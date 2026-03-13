using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Tische;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_BuisnesLogic;

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class CheckInDialog : UserControl
    {
        public CheckInErgebnis Ergebnis { get; private set; }

        private readonly CheckInEingabe _eingabe;
        private readonly MitarbeiterService _mitarbeiterService;
        private readonly TischService _tischService;
        private readonly GastService _gastService;
        private readonly TischbelegungService _tischbelegungService;
        private readonly SlotService _slotService;

        public CheckInDialog(CheckInEingabe eingabe)
        {
            _eingabe = eingabe;
            _mitarbeiterService = new MitarbeiterService();
            _gastService = new GastService();
            _tischService = new TischService();
            _tischbelegungService = new TischbelegungService();
            _slotService = SlotService.Instance;
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CheckInDialog_Load(object sender, EventArgs e)
        {
            // Mitarbeiter-Dropdown immer befüllen
            var mitarbeiter = _mitarbeiterService.GetAllMitarbeiter();
            comboBoxMitarbeiter.DataSource = mitarbeiter;
            comboBoxMitarbeiter.DisplayMember = "FullName"; // z.B. "Vorname Nachname"
            comboBoxMitarbeiter.ValueMember = "PersonalNr";

            if (_eingabe.ReservierungId.HasValue)
                LadeReservierungsdaten(); // Felder vorausfüllen
            else
                LadeWalkInModus(); // Felder leer 

            // FLOW 1: Reservierung vorhanden
            void LadeReservierungsdaten()
            {
                labelTitel.Text = "Check-In: Reservierung";
                lbgastname.Text = _eingabe.GastName;
                numberpersonenanzahl.Value = _eingabe.Personenanzahl ?? 1;

                cmbTisch.Enabled = false;
                numberpersonenanzahl.Enabled = false;
                // Nur den reservierten Tisch anzeigen
                var tisch = _tischService.GetTischByID(_eingabe.TischNr);
                cmbTisch.DataSource = new List<Tisch> { tisch };
                cmbTisch.DisplayMember = nameof(Tisch.Anzeige);
                cmbTisch.ValueMember = nameof(Tisch.Tischnr);
            }
        }

        // FLOW 2: Walk-in 
        private void LadeWalkInModus()
        {
            cmbTisch.Enabled = true;
            numberpersonenanzahl.Enabled = true;
            labelTitel.Text = "Check-In: Gast platzieren";
            lbgastname.Text = _eingabe.GastName;
            TischDropdownAktualisieren();
        }

        private void btnbestaetigen_Click(object sender, EventArgs e)
        {
            try
            {
                var gewählterTisch = (Tisch)cmbTisch.SelectedItem;

                Ergebnis = new CheckInErgebnis
                {
                    TischNr = gewählterTisch.Tischnr,
                    GastId = _eingabe.GastId ?? 0,
                    PersonalNr = (int)comboBoxMitarbeiter.SelectedValue,
                    Personenanzahl = (int)numberpersonenanzahl.Value,
                    Datum = _eingabe.Datum,
                    Slot = _eingabe.Slot,
                    ReservierungId = _eingabe.ReservierungId
                };

                _tischbelegungService.CheckIn(Ergebnis);
                MessageBox.Show("Der Gast wurde erfolgreich Platziert", "Erfolgreich", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                var main = FindForm() as Main;
                if (main != null) main.LoadControl(new Tischübersicht());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            var main = FindForm() as Main;
            if (main != null) main.LoadControl(new Tischübersicht());
        }

        // === HILFSMETHODEN (Private) ===
        private void TischDropdownAktualisieren()
        {
            try
            {
                var personenanzahl = (int)numberpersonenanzahl.Value;

                // Aktuell gewählten Tisch merken
                var vorherTisch = cmbTisch.SelectedItem as Tisch;

                // Dropdown neu befüllen
                // var tische = _tischService.GetGeeigneteTische(personenanzahl);
                var tische = _tischService.GetFreieTische(personenanzahl, DateTime.Today, _slotService.GetSlotInt());
                if (tische == null || tische.Count == 0)
                {
                    cmbTisch.DataSource = null;
                    cmbTisch.Items.Clear();
                    btnbestaetigen.Enabled = false; // Bestätigen sperren

                    MessageBox.Show(
                        $"Es sind aktuell keine freien Tische für {personenanzahl} Person(en) verfügbar.\n" +
                        "Bitte reduzieren Sie die Personenanzahl oder wählen Sie einen anderen Zeitraum.",
                        "Kein Tisch verfügbar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return; // Frühzeitig raus
                }

                btnbestaetigen.Enabled = true;
                cmbTisch.DataSource = tische;
                cmbTisch.DisplayMember = nameof(Tisch.Anzeige);
                cmbTisch.ValueMember = nameof(Tisch.Tischnr);

                // Vorherigen Tisch wieder wählen, falls er noch passt
                if (vorherTisch != null)
                {
                    var nochVorhanden = tische.Find(t => t.Tischnr == vorherTisch.Tischnr);
                    if (nochVorhanden != null) cmbTisch.SelectedItem = nochVorhanden;
                    // sonst bleibt automatisch der erste Tisch gewählt
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void numberpersonenanzahl_ValueChanged(object sender, EventArgs e)
        {
            TischDropdownAktualisieren();
        }
    }
}