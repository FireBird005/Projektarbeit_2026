using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem
{
    public partial class NeuGast : UserControl
    {
        public readonly GastService _gastService;
        public NeuGast()
        {
            InitializeComponent();
            _gastService = new GastService();
        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {

                main.LoadControl(new GastVerwaltung());
            }
        }

        private void btnGastSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                int id = _gastService.AddGast(new Gast
                {
                    Vorname  = tbvorname.Text,
                    Nachname = tbnachname.Text,
                    Telefon = tbtelefonnummer.Text
                });
            
                MessageBox.Show($"Neuer Gast wurde mit der ID {id} erfolgreich angelegt","Erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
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
    }
}
