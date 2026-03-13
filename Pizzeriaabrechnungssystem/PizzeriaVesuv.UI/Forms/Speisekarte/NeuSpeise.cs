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
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    public partial class NeuSpeise : UserControl
    {
        private readonly SpeiseService _speiseService;
        public NeuSpeise()
        {
            _speiseService = new SpeiseService();
            InitializeComponent();
        }

        private void btnAbbrechen_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new BearbeitenSpeisekarte());
            }
        }

        private void btnResWeiter_Click(object sender, EventArgs e)
        {
            try
            {

                if (!decimal.TryParse(
                        tbxPreis.Text.Replace('.', ','),   
                        System.Globalization.NumberStyles.Number,
                        System.Globalization.CultureInfo.CurrentCulture,
                        out decimal preis))
                {
                    MessageBox.Show(
                        "Bitte einen gültigen Preis eingeben (z.B. 12,00).",
                        "Ungültige Eingabe",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return; 
                }
                int id = _speiseService.AddSpeise(new Speise
                {
                    Bezeichnung = tbxMenubez.Text,
                    Beschreibung = rtbxBeschreibung.Text,
                    Preis = preis
                });
            
                MessageBox.Show($"Neue Speise wurde mit der ID {id} erfolgreich angelegt","Erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Main main = this.FindForm() as Main;
                if (main != null)
                {

                    main.LoadControl(new BearbeitenSpeisekarte());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
