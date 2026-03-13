using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.NeueReservierungen;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;


namespace Pizzeriaabrechnungssystem
{
    public partial class ReservierungAdd : UserControl
    {
        private readonly GastService _gastService;
        public ReservierungAdd()
        {
            InitializeComponent();
            _gastService = new GastService();
        }

        private void btnGastNeu_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;

            if (main != null)
            {
                main.LoadControl(new ResNeuGast());
            }
        }

        private void btnReservierenAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new NeueReservierungen());
            }
        }

        private void btnReservieren_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                DataGridViewRow row = dgvGast.SelectedRows[0];
                
                int id = int.Parse(row.Cells["ID"].Value.ToString());

                main.LoadControl(new ReservierungsErstellen(id));
            }
        }

        private void ReservierungAdd_Load(object sender, EventArgs e)
        {
            dgvGast.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvGast.MultiSelect = false;
            dgvGast.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGast.AllowUserToResizeRows = false;
            
            try
            {
                dgvGast.AutoGenerateColumns = false; // Verhindert doppelte Auto-Spalten

                // Spalten mit DataPropertyName hinzufügen
                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID"; 
                colID.Width = 93;
                dgvGast.Columns.Add(colID);

                var colVorname = new DataGridViewTextBoxColumn();
                colVorname.HeaderText = "Vorname";
                colVorname.Name = "Vorname";
                colVorname.DataPropertyName = "Vorname"; 
                colVorname.Width = 290;
                dgvGast.Columns.Add(colVorname);

                var colNachname = new DataGridViewTextBoxColumn();
                colNachname.HeaderText = "Nachname";
                colNachname.Name = "Nachname";
                colNachname.DataPropertyName = "Nachname";
                colNachname.Width = 294;
                dgvGast.Columns.Add(colNachname);

                var colTelefon = new DataGridViewTextBoxColumn();
                colTelefon.HeaderText = "Telefon";
                colTelefon.Name = "Telefon";
                colTelefon.DataPropertyName = "Telefon";
                colTelefon.Width = 331;
                dgvGast.Columns.Add(colTelefon);

                // DataSource danach setzen
                dgvGast.DataSource = _gastService.GetAlleGaeste().Select(g => new
                {
                    ID = g.Gastid,
                    Vorname = g.Vorname,
                    Nachname = g.Nachname,
                    Telefon = g.Telefon,
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvGast_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbxSuchleiste_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Gast> gaeste = _gastService.SucheGast(tbxSuchleiste.Text);

                dgvGast.DataSource = null;
                dgvGast.DataSource = gaeste.Select(g => new {
                    ID = g.Gastid,
                    Vorname = g.Vorname,
                    Nachname = g.Nachname,
                    Telefon = g.Telefon,
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
