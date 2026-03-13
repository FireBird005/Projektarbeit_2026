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
using PizzeriaVesuv.Models.Models_BuisnesLogic;

namespace Pizzeriaabrechnungssystem.Forms.Mitarbeiter
{
    public partial class MitarbeiterBearbeiten : UserControl
    {
        private readonly MitarbeiterService _mitarbeiterservice;
        public MitarbeiterBearbeiten(string id, string vorname, string nachname, string bereich)
        {
            InitializeComponent();

            _mitarbeiterservice = new MitarbeiterService();
            
            lblMitarbeiterID.Text = id;
            tboxVornameMitarbeiter.Text = vorname;
            tboxNachnameMitarbeiter.Text = nachname;
            tbBereich.Text = bereich;
            var mitarbeiter = _mitarbeiterservice.GetMitarbeiterByPersonalNr(Convert.ToInt32(id));
            tbBenutzername.Text = mitarbeiter.Benutzername;
           
        }

        
        private void MitarbeiterBearbeiten_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnMitarbeiterAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new MitarbeiterVerwaltung());
            }
        }

        private void btnMitarbeiterSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                _mitarbeiterservice.UpdateMitarbeiter(new MitarbeiterAnlegen
                {
                   Personalnr = int.Parse(lblMitarbeiterID.Text),
                   Vorname = tboxVornameMitarbeiter.Text,
                   Nachname = tboxNachnameMitarbeiter.Text,
                   Bereich = tbBereich.Text,
                   Benutzername = tbBenutzername.Text
                });
                Main main = this.FindForm() as Main;
                if (main != null)
                {

                    main.LoadControl(new MitarbeiterVerwaltung());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoeschen_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show($"Möchten Sie den Mitarbeiter wirklich löschen?", 
                    "Bestätigung", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _mitarbeiterservice.DeleteMitarbeiter(int.Parse(lblMitarbeiterID.Text));
                    MessageBox.Show($"Der Mitarbeiter mit der ID {int.Parse(lblMitarbeiterID.Text)} wurde Gelöscht");
                    Main main = this.FindForm() as Main;
                    if (main != null)
                    {

                        main.LoadControl(new MitarbeiterVerwaltung());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            var mitarbeiter = _mitarbeiterservice.GetMitarbeiterByPersonalNr(Convert.ToInt32(lblMitarbeiterID.Text));


            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new MitarbeiterPasswort(mitarbeiter.Benutzername));
            }
        }
    }
}
