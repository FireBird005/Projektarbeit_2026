using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzeriaabrechnungssystem.Forms.Umsätze
{
    public partial class TischUmsatzanalyse : UserControl
    {
        public TischUmsatzanalyse(string id)
        {
            InitializeComponent();
            lblTischID.Text = id;
        }

        private void TischUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenTisch.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenTisch.MultiSelect = false;
            dgvRechnungenTisch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenTisch.AllowUserToResizeRows = false;

            try
            {
                dgvRechnungenTisch.AutoGenerateColumns = false;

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
                colGesamtbetrag.Width = 197;
                dgvRechnungenTisch.Columns.Add(colGesamtbetrag);

                var colBezahlt = new DataGridViewTextBoxColumn();
                colBezahlt.HeaderText = "Bezahlt";
                colBezahlt.Name = "Bezahlt";
                colBezahlt.DataPropertyName = "Bezahlt";
                colBezahlt.Width = 155;
                dgvRechnungenTisch.Columns.Add(colBezahlt);

                // dgvRechnungenTisch.DataSource = _rechnungService.GetByTisch(lblTischID.Text).Select(r => new
                // {
                //     ID = r.RechnungNr,
                //     Gast = r.Gast,
                //     Mitarbeiter = r.Mitarbeiter,
                //     Tisch = r.Tisch,
                //     Gesamtbetrag = r.Gesamtbetrag,
                //     Bezahlt = r.Bezahlt
                // }).ToList();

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
    }
}
