using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzeriaVesuv.Models;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Umsätze
{
    public partial class TischUmsatzanalyse : UserControl
    {
        private readonly UmsatzanalyseService _umsatzService;
        public TischUmsatzanalyse(string id)
        {
            InitializeComponent();
            _umsatzService = new UmsatzanalyseService();
            lblTischID.Text = id;
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_TAG);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_WOCHE);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_MONAT);
            cmbTWM.SelectedIndex = 0; // Standardmäßig "Letzter Tag" vorauswählen
        }

        private void TischUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenTisch.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenTisch.MultiSelect = false;
            dgvRechnungenTisch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenTisch.AllowUserToResizeRows = false;

            Loaddgv();
        }
        private void Loaddgv()
        {
            dgvRechnungenTisch.DataSource = null;

            if (cmbTWM.SelectedItem == null) return;

            dgvRechnungenTisch.DataSource = null;

            try
            {
                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 77;
                dgvRechnungenTisch.Columns.Add(colID);

                var colGast = new DataGridViewTextBoxColumn();
                colGast.HeaderText = "Gast";
                colGast.Name = "Gast";
                colGast.DataPropertyName = "Gast";
                colGast.Width = 270;
                dgvRechnungenTisch.Columns.Add(colGast);

                var colMitarbeiter = new DataGridViewTextBoxColumn();
                colMitarbeiter.HeaderText = "Mitarbeiter";
                colMitarbeiter.Name = "Mitarbeiter";
                colMitarbeiter.DataPropertyName = "Mitarbeiter";
                colMitarbeiter.Width = 274;
                dgvRechnungenTisch.Columns.Add(colMitarbeiter);



                var colGesamtbetrag = new DataGridViewTextBoxColumn();
                colGesamtbetrag.HeaderText = "Gesamtbetrag";
                colGesamtbetrag.Name = "Gesamtbetrag";
                colGesamtbetrag.DataPropertyName = "Gesamtbetrag";
                colGesamtbetrag.Width = 351;
                dgvRechnungenTisch.Columns.Add(colGesamtbetrag);
                
                DateTime startDatum = dtpDatum.Value.Date;
                string zeitraum     = cmbTWM.Text; 
                // ComboBox Items: "Letzter Tag", "Letzte Woche", "Letzter Monat"
                
                
                dgvRechnungenTisch.DataSource = _umsatzService.GetUmsatzByTisch(int.Parse(lblTischID.Text), startDatum, zeitraum).Select(u => new
                {
                    ID = u.RechnungId,
                    Gast = u.Gastname,
                    Mitarbeiter = u.Mitarbeitername,
                    Gesamtbetrag = u.Gesamtbetrag
                }).ToList();



                decimal gesamt = 0;
                foreach (DataGridViewRow row in dgvRechnungenTisch.Rows)
                {
                    if (row.Cells["Gesamtbetrag"].Value != null)
                    {
                        decimal betrag;
                        if (decimal.TryParse(row.Cells["Gesamtbetrag"].Value.ToString(), out betrag))
                            gesamt += betrag;
                    }
                }
                lblGesamtumsatz.Text = gesamt.ToString("0.00") + " €";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDatum_ValueChanged(object sender, EventArgs e)
        {
            Loaddgv();
        }

        private void cmbTWM_SelectedIndexChanged(object sender, EventArgs e)
        {
            Loaddgv();
        }
    }
}
