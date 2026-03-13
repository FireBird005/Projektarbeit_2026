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
using Pizzeriaabrechnungssystem.Forms;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Tische
{
    public partial class TischeVerwalten : UserControl
    {
        private readonly TischService _tischService;

        public TischeVerwalten()
        {
            _tischService = new TischService();
            InitializeComponent();

        }

        private void TischeBearbeiten_Load(object sender, EventArgs e)
        {
            dgvTische.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvTische.MultiSelect = false;
            dgvTische.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTische.AllowUserToResizeRows = false;



            try
            {
                dgvTische.AutoGenerateColumns = false; // Verhindert doppelte Auto-Spalten

                // Spalten mit DataPropertyName hinzufügen
                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID";
                colID.Width = 154;
                dgvTische.Columns.Add(colID);

                var colPersonenanzahl = new DataGridViewTextBoxColumn();
                colPersonenanzahl.HeaderText = "Personenanzahl";
                colPersonenanzahl.Name = "Personenanzahl";
                colPersonenanzahl.DataPropertyName = "Personenanzahl";
                colPersonenanzahl.Width = 285;
                dgvTische.Columns.Add(colPersonenanzahl);

                var colLage = new DataGridViewTextBoxColumn();
                colLage.HeaderText = "Lage";
                colLage.Name = "Lage";
                colLage.DataPropertyName = "Lage";
                colLage.Width = 570;
                dgvTische.Columns.Add(colLage);


                // DataSource danach setzen
                dgvTische.DataSource = _tischService.GetAlleTische().Select(t => new
                {
                    ID = t.Tischnr,
                    Personenanzahl = t.Plaetze,
                    Lage = t.Lage
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnBearbeitenTisch_Click(object sender, EventArgs e)
        {
            try 
            {  if (dgvTische.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Bitte wählen Sie einen Tisch aus.");
                    return;
                }


                DataGridViewRow row = dgvTische.SelectedRows[0];


                string id = row.Cells["ID"].Value?.ToString();
                string personenanzahl = row.Cells["Personenanzahl"].Value?.ToString();
                string lage = row.Cells["Lage"].Value?.ToString();


                Main main = this.FindForm() as Main;
                if (main != null)
                {
                main.LoadControl(new TischBearbeiten(id, personenanzahl, lage));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvTische_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btnBestellung_Click(object sender, EventArgs e)
        {

        }

        private void btTischHinzufügen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;

            if (main != null)
            {
                main.LoadControl(new TischHinzufügen());
            }
        }
    }
}
