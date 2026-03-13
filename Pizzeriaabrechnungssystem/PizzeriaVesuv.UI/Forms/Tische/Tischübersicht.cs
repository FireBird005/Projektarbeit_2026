using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using  PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_DataAcces;

namespace Pizzeriaabrechnungssystem.Forms.Tische
{
    public partial class Tischübersicht : UserControl
    {
        private readonly TischService _tischService;
        private readonly RechnungService _rechnungService;
        public Tischübersicht()
        {
            InitializeComponent();
            _tischService = new TischService();
            _rechnungService = new RechnungService();
        }

        private void Tischübersicht_Load(object sender, EventArgs e)
        {
            
            RefreshTischbelegung();

            dgvTische.Font = new Font("MS Reference Sans Serif", 11.25F);
            dgvTische.MultiSelect = false;
            dgvTische.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTische.AllowUserToResizeRows = false;



            dgvTische.AutoGenerateColumns = false; 

            dgvTische.Columns.Clear();
            dgvTische.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID",            HeaderText = "ID",             DataPropertyName = "ID",            Width = 118 });
            dgvTische.Columns.Add(new DataGridViewTextBoxColumn { Name = "Personenanzahl",HeaderText = "Personenanzahl", DataPropertyName = "Personenanzahl",Width = 179 });
            dgvTische.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status",        HeaderText = "Status",         DataPropertyName = "Status",        Width = 150 });
            dgvTische.Columns.Add(new DataGridViewTextBoxColumn { Name = "Gast",          HeaderText = "Gast",           DataPropertyName = "Gast",          Width = 271 });
            dgvTische.Columns.Add(new DataGridViewTextBoxColumn { Name = "Lage",          HeaderText = "Lage",           DataPropertyName = "Lage",          Width = 290 });

            dgvTische.DataSource = _tischService.GetTischBelegungDetails().Select(t => new
            {
                ID = t.TischNr,
                Personenanzahl = t.Personenanzahl,
                Status = t.StatusAnzeige,
                Gast = t.GastName,
                Lage = t.Lage
            }).ToList();
        }

        private void btnBestellung_Click(object sender, EventArgs e)
        {
            if (dgvTische.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen Tisch auswählen.");
                return;
            }

            int tischNr = (int)dgvTische.SelectedRows[0].Cells["ID"].Value;

            var details = _tischService.GetTischBelegungDetails();
            var tischDetail = details.FirstOrDefault(t => t.TischNr == tischNr);

            if (tischDetail == null || !tischDetail.BelegungID.HasValue)
            {
                MessageBox.Show("Dieser Tisch hat keine aktive Belegung. Bitte zuerst einen Gast platzieren.");
                return;
            }

            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new NeuBestellung(
                    belegungId: tischDetail.BelegungID.Value,      
                    personalnr: tischDetail.PersonalNr.Value,      
                    gastName:   tischDetail.GastName               
                ));
            }
        }

        private void btnPlatzieren_Click(object sender, EventArgs e)
        {
            if (dgvTische.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen freien Tisch auswählen.");
                return;  
            }
            
            // ID aus der Zeile lesen, dann echtes Objekt per Service holen
            int tischid = (int)dgvTische.SelectedRows[0].Cells["ID"].Value;
            Tisch tisch = _tischService.GetTischByID(tischid);
            
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new BestellungenGast(tisch));
            }
        }

        private void dgvTische_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        
        public void RefreshTischbelegung()
        {
            var details = _tischService.GetTischBelegungDetails();
            dgvTische.DataSource = details;
        }

        private void btnRechnung_Click(object sender, EventArgs e)
        {
            if (dgvTische.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte einen Tisch auswählen.");
                return;
            }

            int tischNr = (int)dgvTische.SelectedRows[0].Cells["ID"].Value;

            var details = _tischService.GetTischBelegungDetails();
            var tischDetail = details.FirstOrDefault(t => t.TischNr == tischNr);

            if (tischDetail == null || !tischDetail.BelegungID.HasValue)
            {
                MessageBox.Show("Dieser Tisch hat keine aktive Belegung. Bitte zuerst einen Gast platzieren.");
                return;
            }

            _rechnungService.NeueRechnung(tischDetail.BelegungID.Value);
            MessageBox.Show("Rechnung wurde erstellt");

        }
    }
}
