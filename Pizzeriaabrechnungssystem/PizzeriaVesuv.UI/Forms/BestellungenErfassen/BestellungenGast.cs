using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms;
using Pizzeriaabrechnungssystem.Forms.Tische;
using Pizzeriaabrechnungssystem;
using  PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_BuisnesLogic;
using PizzeriaVesuv.Models.Models_DataAcces;

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class BestellungenGast : UserControl
    {
        private readonly GastService _gastService;
        private readonly Tisch _tisch;
        private readonly SlotService _slotService;
        
        public BestellungenGast(Tisch tisch)
        {
            _gastService = new GastService();
            _slotService = SlotService.Instance;
            _tisch = tisch;  
            InitializeComponent();
        }

        private void btnBestellungAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new Tischübersicht());
            }
        }

        private void BestellungenGast_Load(object sender, EventArgs e)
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

        private void btnBestGastNeu_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;

            if (main != null)
            {
                main.LoadControl(new BestelNeuGast(_tisch));
            }
        }

        private void btnWeiter_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvGast.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Bitte wählen Sie einen Gast aus.");
                    return;
                }
                
                DataGridViewRow row = dgvGast.SelectedRows[0];
                int id = int.Parse(row.Cells[0].Value.ToString());

                
                Main main = this.FindForm() as Main;

                if (main != null)
                {
                    main.LoadControl(new CheckInDialog(new CheckInEingabe
                    {
                        TischNr = _tisch.Tischnr,
                        GastId  = id,
                        GastName  = _gastService.GetVorAndNachnameById(id),
                        Datum =  DateTime.Now,
                        Slot = _slotService.GetSlotInt()
                    }));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
