using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Mitarbeiter;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;

namespace Pizzeriaabrechnungssystem
{
    public partial class MitarbeiterVerwaltung : UserControl
    {
        private readonly MitarbeiterService _mitarbeiterservice = new MitarbeiterService();
        public MitarbeiterVerwaltung()
        {
            InitializeComponent();
            _mitarbeiterservice =  new MitarbeiterService();
        }

        private void btnMitarbeiterNeu_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;

            if (main != null)
            {
                main.LoadControl(new NeuMitarbeiter());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMitarbeiter.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Bitte wählen Sie einen Mitarbeiter aus.");
                    return;
                }


                DataGridViewRow row = dgvMitarbeiter.SelectedRows[0];


                string id = row.Cells["ID"].Value?.ToString();
                string vorname = row.Cells["Vorname"].Value?.ToString();
                string nachname = row.Cells["Nachname"].Value?.ToString();
                string bereich = row.Cells["Bereich"].Value?.ToString();

                Main main = this.FindForm() as Main;
                if (main != null)
                {
                    main.LoadControl(new MitarbeiterBearbeiten(id, vorname, nachname, bereich));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MitarbeiterVerwaltung_Load(object sender, EventArgs e)
        {
            dgvMitarbeiter.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvMitarbeiter.MultiSelect = false;
            dgvMitarbeiter.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMitarbeiter.AllowUserToResizeRows = false;


          
            try
            {
                dgvMitarbeiter.AutoGenerateColumns = false; // Verhindert doppelte Auto-Spalten

                // Spalten mit DataPropertyName hinzufügen
                var colID = new DataGridViewTextBoxColumn();
                colID.HeaderText = "ID";
                colID.Name = "ID";
                colID.DataPropertyName = "ID"; 
                colID.Width = 93;
                dgvMitarbeiter.Columns.Add(colID);

                var colVorname = new DataGridViewTextBoxColumn();
                colVorname.HeaderText = "Vorname";
                colVorname.Name = "Vorname";
                colVorname.DataPropertyName = "Vorname"; 
                colVorname.Width = 290;
                dgvMitarbeiter.Columns.Add(colVorname);

                var colNachname = new DataGridViewTextBoxColumn();
                colNachname.HeaderText = "Nachname";
                colNachname.Name = "Nachname";
                colNachname.DataPropertyName = "Nachname";
                colNachname.Width = 294;
                dgvMitarbeiter.Columns.Add(colNachname);

                var colBereich = new DataGridViewTextBoxColumn();
                colBereich.HeaderText = "Bereich";
                colBereich.Name = "Bereich";
                colBereich.DataPropertyName = "Bereich";
                colBereich.Width = 331;
                dgvMitarbeiter.Columns.Add(colBereich);

                // DataSource danach setzen
                dgvMitarbeiter.DataSource = _mitarbeiterservice.GetAllMitarbeiter().Select(m => new
                {
                    ID = m.Personalnr,
                    Vorname = m.Vorname,
                    Nachname = m.Nachname,
                    Bereich = m.Bereich
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvMitarbeiter_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Mitarbeiter> mitarbeiter = _mitarbeiterservice.SucheMitarbeiter(tbSuchleiste.Text);

                dgvMitarbeiter.DataSource = null;
                dgvMitarbeiter.DataSource = mitarbeiter.Select(m => new
                {
                    ID = m.Personalnr,
                    Vorname = m.Vorname,
                    Nachname = m.Nachname,
                    Bereich = m.Bereich
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
