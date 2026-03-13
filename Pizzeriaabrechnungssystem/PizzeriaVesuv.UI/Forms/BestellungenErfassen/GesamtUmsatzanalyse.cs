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
    public partial class GesamtUmsatzanalyse : UserControl
    {
        public GesamtUmsatzanalyse()
        {
            InitializeComponent();
        }

        private void GesamtUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenU.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenU.MultiSelect = false;
            dgvRechnungenU.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenU.AllowUserToResizeRows = false;

            try
            {
                dgvRechnungenU.AutoGenerateColumns = false;

                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 77;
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
                colGesamtbetrag.Width = 194;
                dgvRechnungenU.Columns.Add(colGesamtbetrag);

                var colBezahlt = new DataGridViewTextBoxColumn();
                colBezahlt.HeaderText = "Bezahlt";
                colBezahlt.Name = "Bezahlt";
                colBezahlt.DataPropertyName = "Bezahlt";
                colBezahlt.Width = 155;
                dgvRechnungenU.Columns.Add(colBezahlt);

                // dgvRechnungenU.DataSource = _rechnungService.GetAll().Select(r => new
                // {
                //     ID = r.RechnungNr,
                //     Gast = r.Gast,
                //     Mitarbeiter = r.Mitarbeiter,
                //     Tisch = r.Tisch,
                //     Gesamtbetrag = r.Gesamtbetrag,
                //     Bezahlt = r.Bezahlt
                // }).ToList();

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

        private void dgvRechnungenU_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
