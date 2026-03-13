using PizzeriaVesuv.BuisnesLogic.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzeriaabrechnungssystem.Forms.Rechnungen
{
    public partial class Rechnungen : UserControl
    {
        private readonly RechnungService _rechnungService;
        private readonly GastService _gastService;
        
        public Rechnungen()
        {
            _rechnungService = new RechnungService();
            _gastService = new GastService();
            InitializeComponent();
        }

        private void Rechnungen_Load(object sender, EventArgs e)
        {

            dgvRechnungen.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvRechnungen.MultiSelect = false;
            dgvRechnungen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRechnungen.AllowUserToResizeRows = false;
            try
            {
                dgvRechnungen.AutoGenerateColumns = false; // Verhindert doppelte Auto-Spalten

                // Spalten mit DataPropertyName hinzufügen
                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 78;
                dgvRechnungen.Columns.Add(colID);

                var colGast = new DataGridViewTextBoxColumn();
                colGast.HeaderText = "Gast";
                colGast.Name = "Gast";
                colGast.DataPropertyName = "Gast";
                colGast.Width = 318;
                dgvRechnungen.Columns.Add(colGast);

                var colTischID = new DataGridViewTextBoxColumn();
                colTischID.HeaderText = "TischID";
                colTischID.Name = "TischID";
                colTischID.DataPropertyName = "TischID";
                colTischID.Width = 191;
                dgvRechnungen.Columns.Add(colTischID);

                var colGesamtbetrag = new DataGridViewTextBoxColumn();
                colGesamtbetrag.HeaderText = "Gesamtbetrag";
                colGesamtbetrag.Name = "Gesamtbetrag";
                colGesamtbetrag.DataPropertyName = "Gesamtbetrag";
                colGesamtbetrag.Width = 421;
                dgvRechnungen.Columns.Add(colGesamtbetrag);

               // DataSource danach setzen
               dgvRechnungen.DataSource = _rechnungService.GetAlleRechnungenMitDetails().Select(r => new
                {
                    ID           = r.RechnungId,
                    Gast         = r.GastName,
                    TischID      = r.TischNr,
                    Gesamtbetrag = r.Gesamtbetrag
                }).ToList(); 

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dgvRechnungen.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte wählen Sie eine Reservierung aus.");
                return;
            }


            DataGridViewRow row = dgvRechnungen.SelectedRows[0];
            string id = row.Cells["ID"].Value?.ToString();
            


            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new RechnungenDetails(id));
            }
        }
    }
}
