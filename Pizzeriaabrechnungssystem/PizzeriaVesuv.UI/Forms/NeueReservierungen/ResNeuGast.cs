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
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.NeueReservierungen
{
    public partial class ResNeuGast : UserControl
    {
        public readonly GastService _gastService;
        public ResNeuGast()
        {
            _gastService = new GastService();
            InitializeComponent();
        }

        private void btnGastSpeichern_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                try
                {
                    int id = _gastService.AddGast(new Gast
                    {
                        Vorname  = tbxVorname.Text,
                        Nachname = tbxNachname.Text,
                        Telefon = tbxTelefon.Text
                    });
            
                    MessageBox.Show($"Neuer Gast wurde mit der ID {id} erfolgreich angelegt","Erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                    main.LoadControl(new ReservierungsErstellen(id));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new ReservierungAdd());
            }
        }

        private void ResNeuGast_Load(object sender, EventArgs e)
        {

        }
    }
}
