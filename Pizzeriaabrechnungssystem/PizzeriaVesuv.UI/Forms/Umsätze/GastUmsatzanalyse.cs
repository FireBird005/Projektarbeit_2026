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
    public partial class GastUmsatzanalyse : UserControl
    {
        private readonly UmsatzanalyseService _umsatzService;
        public GastUmsatzanalyse(string id, string gastvorname, string gastnachname)
        {
            InitializeComponent();
            _umsatzService = new UmsatzanalyseService();
            lblGastID.Text = id;
            lblGastname.Text = gastvorname + " " + gastnachname;
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_TAG);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_WOCHE);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_MONAT);
            cmbTWM.SelectedIndex = 0; // Standardmäßig "Letzter Tag" vorauswählen
        }

        private void GastUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenGast.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenGast.MultiSelect = false;
            dgvRechnungenGast.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenGast.AllowUserToResizeRows = false;

            Loaddgv();
        }
        
        private void Loaddgv()
        {
            if (cmbTWM.SelectedItem == null) return;

            dgvRechnungenGast.DataSource = null;

            try
            {
                dgvRechnungenGast.AutoGenerateColumns = false;

                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 78;
                dgvRechnungenGast.Columns.Add(colID);

                var colMitarbeiter = new DataGridViewTextBoxColumn();
                colMitarbeiter.HeaderText = "Mitarbeiter";
                colMitarbeiter.Name = "Mitarbeiter";
                colMitarbeiter.DataPropertyName = "Mitarbeiter";
                colMitarbeiter.Width = 238;
                dgvRechnungenGast.Columns.Add(colMitarbeiter);

                var colTisch = new DataGridViewTextBoxColumn();
                colTisch.HeaderText = "Tisch";
                colTisch.Name = "Tisch";
                colTisch.DataPropertyName = "Tisch";
                colTisch.Width = 221;
                dgvRechnungenGast.Columns.Add(colTisch);

                var colGesamtbetrag = new DataGridViewTextBoxColumn();
                colGesamtbetrag.HeaderText = "Gesamtbetrag";
                colGesamtbetrag.Name = "Gesamtbetrag";
                colGesamtbetrag.DataPropertyName = "Gesamtbetrag";
                colGesamtbetrag.Width = 436;
                dgvRechnungenGast.Columns.Add(colGesamtbetrag);
                
                DateTime startDatum = dtpDatum.Value.Date;
                string zeitraum     = cmbTWM.Text; 
                // ComboBox Items: "Letzter Tag", "Letzte Woche", "Letzter Monat"
                
                
                dgvRechnungenGast.DataSource = _umsatzService.GetUmsatzByGast(int.Parse(lblGastID.Text), startDatum, zeitraum).Select(u => new
                {
                    ID = u.RechnungId,
                    Mitarbeiter = u.Mitarbeitername,
                    Tisch = u.TischNr,
                    Gesamtbetrag = u.Gesamtbetrag
                }).ToList();



                decimal gesamt = 0;
                foreach (DataGridViewRow row in dgvRechnungenGast.Rows)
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
