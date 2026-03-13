using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Umsätze
{
    public partial class UTisch : UserControl
    {
        private readonly TischService _tischService;
        
        public UTisch()
        {
            _tischService = new TischService();
            InitializeComponent();
        }

        private void btnWeiter_Click(object sender, EventArgs e)
        {
            if (dgvTische.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte wählen Sie einen Tisch aus.");
                return;
            }


            DataGridViewRow row = dgvTische.SelectedRows[0];


            string id = row.Cells["ID"].Value?.ToString();


            Control panel = this.Parent;
            if (panel != null)
            {
                UserControl uc = new TischUmsatzanalyse(id);
                uc.Dock = DockStyle.Fill;
                panel.Controls.Clear();
                panel.Controls.Add(uc);
            }
        }

        private void UTisch_Load(object sender, EventArgs e)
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

    
    }
}
