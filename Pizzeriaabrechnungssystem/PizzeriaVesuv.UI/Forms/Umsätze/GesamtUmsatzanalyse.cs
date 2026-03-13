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
using PizzeriaVesuv.Entities;

namespace Pizzeriaabrechnungssystem.Forms.Umsätze
{
    public partial class GesamtUmsatzanalyse : UserControl
    {
        private readonly UmsatzanalyseService _umsatzService;
        public GesamtUmsatzanalyse()
        {
            _umsatzService = new UmsatzanalyseService();
            InitializeComponent();
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_TAG);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_WOCHE);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_MONAT);
            cmbTWM.SelectedIndex = 0; // Standardmäßig "Letzter Tag" vorauswählen
        }

        private void GesamtUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenU.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenU.MultiSelect = false;
            dgvRechnungenU.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenU.AllowUserToResizeRows = false;

            Loaddgv();
        }

        private void dgvRechnungenU_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void Loaddgv()
        {
            dgvRechnungenU.DataSource = null;

            if (cmbTWM.SelectedItem == null) return;
            
              try
            {
                dgvRechnungenU.AutoGenerateColumns = false;

                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 78;
                dgvRechnungenU.Columns.Add(colID);

                var colGast = new DataGridViewTextBoxColumn();
                colGast.HeaderText = "Gast";
                colGast.Name = "Gast";
                colGast.DataPropertyName = "Gast";
                colGast.Width = 241;
                dgvRechnungenU.Columns.Add(colGast);

                var colMitarbeiter = new DataGridViewTextBoxColumn();
                colMitarbeiter.HeaderText = "Mitarbeiter";
                colMitarbeiter.Name = "Mitarbeiter";
                colMitarbeiter.DataPropertyName = "Mitarbeiter";
                colMitarbeiter.Width = 161;
                dgvRechnungenU.Columns.Add(colMitarbeiter);

                var colTisch = new DataGridViewTextBoxColumn();
                colTisch.HeaderText = "Tisch";
                colTisch.Name = "Tisch";
                colTisch.DataPropertyName = "Tisch";
                colTisch.Width = 146;
                dgvRechnungenU.Columns.Add(colTisch);

                var colGesamtbetrag = new DataGridViewTextBoxColumn();
                colGesamtbetrag.HeaderText = "Gesamtbetrag";
                colGesamtbetrag.Name = "Gesamtbetrag";
                colGesamtbetrag.DataPropertyName = "Gesamtbetrag";
                colGesamtbetrag.Width = 349;
                dgvRechnungenU.Columns.Add(colGesamtbetrag);
                
                DateTime startDatum = dtpDatum.Value.Date;
                string zeitraum     = cmbTWM.Text; 
                // ComboBox Items: "Letzter Tag", "Letzte Woche", "Letzter Monat"
                
                
                dgvRechnungenU.DataSource = _umsatzService.GetUmsatzGesamt(startDatum, zeitraum).Select(u => new
                {
                    ID = u.RechnungId,
                    Gast = u.Gastname,
                    Mitarbeiter = u.Mitarbeitername,
                    Tisch = u.TischNr,
                    Gesamtbetrag = u.Gesamtbetrag
                }).ToList();



                decimal gesamt = 0;
                foreach (DataGridViewRow row in dgvRechnungenU.Rows)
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
