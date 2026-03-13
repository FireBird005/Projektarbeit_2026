using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Speisekarte;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    public partial class BearbeitenSpeisekarte : UserControl
    {
        private readonly SpeiseService _speiseService;
        public BearbeitenSpeisekarte()
        {
            _speiseService = new SpeiseService();
            InitializeComponent();
        }

        private void btnBearbeitenSpeis_Click(object sender, EventArgs e)
        {
            if (dgvSpeisekarte.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte wählen Sie eine Speise aus.");
                return;
            }


            DataGridViewRow row = dgvSpeisekarte.SelectedRows[0];


            string id = row.Cells["ID"].Value?.ToString();
            string menübezeichnung = row.Cells["Menübezeichnung"].Value?.ToString();
            string preis = row.Cells["Preis"].Value?.ToString();
            string beschreibung = row.Cells["Beschreibung"].Value?.ToString();


            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new SpeiseBearbeiten(id, menübezeichnung, preis, beschreibung));
            }
        }

        private void BearbeitenSpeisekarte_Load(object sender, EventArgs e)
        {


            dgvSpeisekarte.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvSpeisekarte.MultiSelect = false;
            dgvSpeisekarte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSpeisekarte.AllowUserToResizeRows = false;

            try
            {
                dgvSpeisekarte.AutoGenerateColumns = false; // Verhindert doppelte Auto-Spalten

                // Spalten mit DataPropertyName hinzufügen
                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID"; 
                colID.Width = 97;
                dgvSpeisekarte.Columns.Add(colID);

                var colMenübezeichnung = new DataGridViewTextBoxColumn();
                colMenübezeichnung.HeaderText = "Menübezeichnung";
                colMenübezeichnung.Name = "Menübezeichnung";
                colMenübezeichnung.DataPropertyName = "Menübezeichnung"; 
                colMenübezeichnung.Width = 271;
                dgvSpeisekarte.Columns.Add(colMenübezeichnung);

                var colPreis = new DataGridViewTextBoxColumn();
                colPreis.HeaderText = "Preis";
                colPreis.Name = "Preis";
                colPreis.DataPropertyName = "Preis";
                colPreis.Width = 166;
                dgvSpeisekarte.Columns.Add(colPreis);

                var colBeschreibung = new DataGridViewTextBoxColumn();
                colBeschreibung.HeaderText = "Beschreibung";
                colBeschreibung.Name = "Beschreibung";
                colBeschreibung.DataPropertyName = "Beschreibung";
                colBeschreibung.Width = 475;
                dgvSpeisekarte.Columns.Add(colBeschreibung);

                // DataSource danach setzen
                dgvSpeisekarte.DataSource = _speiseService.GetAlleSpeisen().Select(s => new
                {
                    ID = s.Speiseid,
                    Menübezeichnung = s.Bezeichnung,
                    Preis = s.Preis,
                    Beschreibung = s.Beschreibung,
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void dgvSpeisekarte_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new Speisekarte());
            }
        }

        private void btnGastNeu_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new NeuSpeise());
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Speise> speise = _speiseService.SucheSpeise(tbsuchleiste.Text);

                dgvSpeisekarte.DataSource = null;
                dgvSpeisekarte.DataSource = speise.Select(s => new
                {
                    ID = s.Speiseid,
                    Menübezeichnung = s.Bezeichnung,
                    Preis = s.Preis,
                    Beschreibung = s.Beschreibung,
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
