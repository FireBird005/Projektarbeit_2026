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
    public partial class MitarbeiterUmsatzanalyse : UserControl
    {
        private readonly UmsatzanalyseService _umsatzService;
        public MitarbeiterUmsatzanalyse(string id, string mitarbeitervorname, string mitarbeiternachname)
        {
            InitializeComponent();
            _umsatzService = new UmsatzanalyseService();
            lblMitarbeiterID.Text = id;
            lblMitarbeitername.Text = mitarbeitervorname + " " + mitarbeitervorname;
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_TAG);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_WOCHE);
            cmbTWM.Items.Add(UmsatzanalyseService.ZEITRAUM_MONAT);
            cmbTWM.SelectedIndex = 0; // Standardmäßig "Letzter Tag" vorauswählen

        }

        private void MitarbeiterUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenMitarbeiter.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenMitarbeiter.MultiSelect = false;
            dgvRechnungenMitarbeiter.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenMitarbeiter.AllowUserToResizeRows = false;

            Loaddgv();
        }
        private void Loaddgv()
        {
            if (cmbTWM.SelectedItem == null) return;
            
            dgvRechnungenMitarbeiter.DataSource = null;

            try
            {
                dgvRechnungenMitarbeiter.AutoGenerateColumns = false;

                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 77;
                dgvRechnungenMitarbeiter.Columns.Add(colID);

                var colGast = new DataGridViewTextBoxColumn();
                colGast.HeaderText = "Gast";
                colGast.Name = "Gast";
                colGast.DataPropertyName = "Gast";
                colGast.Width = 317;
                dgvRechnungenMitarbeiter.Columns.Add(colGast);


                var colTisch = new DataGridViewTextBoxColumn();
                colTisch.HeaderText = "Tisch";
                colTisch.Name = "Tisch";
                colTisch.DataPropertyName = "Tisch";
                colTisch.Width = 190;
                dgvRechnungenMitarbeiter.Columns.Add(colTisch);

                var colGesamtbetrag = new DataGridViewTextBoxColumn();
                colGesamtbetrag.HeaderText = "Gesamtbetrag";
                colGesamtbetrag.Name = "Gesamtbetrag";
                colGesamtbetrag.DataPropertyName = "Gesamtbetrag";
                colGesamtbetrag.Width = 391;
                dgvRechnungenMitarbeiter.Columns.Add(colGesamtbetrag);
                
                DateTime startDatum = dtpDatum.Value.Date;
                string zeitraum     = cmbTWM.Text; 
                // ComboBox Items: "Letzter Tag", "Letzte Woche", "Letzter Monat"
                
                
                dgvRechnungenMitarbeiter.DataSource = _umsatzService.GetUmsatzByMitarbeiter(int.Parse(lblMitarbeiterID.Text), startDatum, zeitraum).Select(u => new
                {
                    ID = u.RechnungId,
                    Gast = u.Gastname,
                    Tisch = u.TischNr,
                    Gesamtbetrag = u.Gesamtbetrag
                }).ToList();



                decimal gesamt = 0;
                foreach (DataGridViewRow row in dgvRechnungenMitarbeiter.Rows)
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
