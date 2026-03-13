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

namespace Pizzeriaabrechnungssystem.Forms.Tische
{
    public partial class TischHinzufügen : UserControl
    {
        private readonly TischService _tischService;
        public TischHinzufügen()
        {
            _tischService = new TischService();
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new TischeVerwalten());
            }
        }

        private void btnGastSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                int id = _tischService.AddTisch(new Tisch
                {
                    Plaetze = (int)numericUpDown1.Value,
                    Lage = tbLage.Text
                });
                MessageBox.Show($"Neuer Tisch wurde mit der ID {id} erfolgreich angelegt", "Erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Main main = this.FindForm() as Main;
                if (main != null)
                {

                    main.LoadControl(new TischeVerwalten());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
