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
    public partial class MitarbeiterUmsatzanalyse : UserControl
    {
        public MitarbeiterUmsatzanalyse(string id, string mitarbeitervorname, string mitarbeiternachname)
        {
            InitializeComponent();
            lblMitarbeiterID.Text = id;
            lblMitarbeitername.Text = mitarbeitervorname + " " + mitarbeitervorname;

        }

        private void MitarbeiterUmsatzanalyse_Load(object sender, EventArgs e)
        {
            dgvRechnungenMitarbeiter.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungenMitarbeiter.MultiSelect = false;
            dgvRechnungenMitarbeiter.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungenMitarbeiter.AllowUserToResizeRows = false;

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
                colGesamtbetrag.Width = 236;
                dgvRechnungenMitarbeiter.Columns.Add(colGesamtbetrag);

                var colBezahlt = new DataGridViewTextBoxColumn();
                colBezahlt.HeaderText = "Bezahlt";
                colBezahlt.Name = "Bezahlt";
                colBezahlt.DataPropertyName = "Bezahlt";
                colBezahlt.Width = 155;
                dgvRechnungenMitarbeiter.Columns.Add(colBezahlt);

                // dgvRechnungenMitarbeiter.DataSource = _rechnungService.GetByMitarbeiter(lblMitarbeiterID.Text).Select(r => new
                // {
                //     ID = r.RechnungNr,
                //     Gast = r.Gast,
                //     Mitarbeiter = r.Mitarbeiter,
                //     Tisch = r.Tisch,
                //     Gesamtbetrag = r.Gesamtbetrag,
                //     Bezahlt = r.Bezahlt
                // }).ToList();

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
    }
}
