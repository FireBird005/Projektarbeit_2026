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
using PizzeriaVesuv.Models.Models_BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;

namespace Pizzeriaabrechnungssystem
{
    public partial class NeuMitarbeiter : UserControl
    {
        private readonly MitarbeiterService _mitarbeiterService;
        public NeuMitarbeiter()
        {
            InitializeComponent();
            _mitarbeiterService = new MitarbeiterService();
        }

        private void NeuMitarbeiter_Load(object sender, EventArgs e)
        {
            
        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new MitarbeiterVerwaltung());
            }
        }

        private void btnGastSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                int id = _mitarbeiterService.AddMitarbeiter(new MitarbeiterAnlegen
                {
                    Vorname  = tbvorname.Text,
                    Nachname = tbnachname.Text,
                    Bereich = tbbereich.Text,
                    Benutzername = tbbenutzername.Text,
                    Passwort = tbpasswort.Text
                });
            
                MessageBox.Show($"Neuer Mitarbeiter wurde mit der ID {id} erfolgreich angelegt","Erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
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
    }
}
