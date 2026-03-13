using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;

namespace Pizzeriaabrechnungssystem.Forms.Mitarbeiter
{
    public partial class MitarbeiterPasswort : UserControl
    {
        private readonly MitarbeiterService _mitarbeiterService;
        private string _benutzername;
        public MitarbeiterPasswort(string Benutzername)
        {
            _benutzername = Benutzername;
            _mitarbeiterService = new MitarbeiterService();
            InitializeComponent();


        }

        private void MitarbeiterPasswort_Load(object sender, EventArgs e)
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
                _mitarbeiterService.UpdatePassword(new Benutzer 
                {
                    Benutzername = _benutzername,
                    Passwordnonhash = tboxAltesPassword.Text,
                    NeuesPassword = tboxNeuesPassword.Text,
                } );
            } catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Aktualisieren des Passworts: " + ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



          

            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new MitarbeiterVerwaltung());
            }
        }
    }
}
