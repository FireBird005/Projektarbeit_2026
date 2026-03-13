using Pizzeriaabrechnungssystem.Forms.Tische;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_BuisnesLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class TischBearbeiten : UserControl
    {
        private readonly TischService _tischService;
        public TischBearbeiten(string id, string personenanzahl, string lage)
        {
            _tischService = new TischService();
            InitializeComponent();

            lblTischID.Text = id;
            numberpersonenanzahl.Value = int.Parse(personenanzahl);
            tbLage.Text = lage;


        }

        private void btnGastAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new TischeVerwalten());
            }
        }

        private void TischBearbeiten_Load(object sender, EventArgs e)
        {
           
        }

        private void btnLoeschen_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show($"Möchten Sie den Tisch wirklich löschen?",
                    "Bestätigung",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _tischService.SoftDeleteTisch(int.Parse(lblTischID.Text));
                    MessageBox.Show($"Der Tisch mit der ID {int.Parse(lblTischID.Text)} wurde Gelöscht");
                    Main main = this.FindForm() as Main;
                    if (main != null)
                    {

                        main.LoadControl(new TischeVerwalten());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGastSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                _tischService.EditTisch(new Tisch
                {
                    Tischnr = int.Parse(lblTischID.Text),
                    Plaetze = (int)numberpersonenanzahl.Value,
                    Lage = tbLage.Text
                });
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
