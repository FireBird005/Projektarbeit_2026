using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class BearbeitenGast : UserControl
    {
        private readonly GastService _gastService;
        public BearbeitenGast(string id, string vorname, string nachname, string telefonnummer)
        {
            InitializeComponent();

            lblGastID.Text = id;
            tboxVornameGast.Text = vorname;
            tboxNachnameGast.Text = nachname;
            tboxTelefonnummerGast.Text = telefonnummer;
                _gastService = new GastService();
        }



        private void BearbeitenGast_Load(object sender, EventArgs e)
        {

        }

        // Abbrechen
        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new GastVerwaltung());
            }
        }

        // Änderungen Speichern
        private void btnGastSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                _gastService.EditGast(new Gast
                {
                    Gastid = int.Parse(lblGastID.Text),
                    Vorname = tboxVornameGast.Text,
                    Nachname = tboxNachnameGast.Text,
                    Telefon = tboxTelefonnummerGast.Text
                });
                Main main = this.FindForm() as Main;
                if (main != null)
                {

                    main.LoadControl(new GastVerwaltung());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }

        // Delete Gast
        private void btnLoeschen_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show($"Möchten Sie den Gast wirklich löschen?", 
                    "Bestätigung", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _gastService.DeleteGast(int.Parse(lblGastID.Text));
                    MessageBox.Show($"Der Gast mit der ID {int.Parse(lblGastID.Text)} wurde Gelöscht");
                    Main main = this.FindForm() as Main;
                    if (main != null)
                    {

                        main.LoadControl(new GastVerwaltung());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
