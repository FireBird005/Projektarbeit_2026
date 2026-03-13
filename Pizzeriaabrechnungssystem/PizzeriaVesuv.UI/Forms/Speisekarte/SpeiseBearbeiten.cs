using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Speisekarte;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;

namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    public partial class SpeiseBearbeiten : UserControl
    {
        private readonly SpeiseService _speiseService;
        public SpeiseBearbeiten(string id, string menübezeichnung, string preis, string beschreibung)
        {
            _speiseService = new SpeiseService();
            InitializeComponent();

            lblSpeiseID.Text = id;
            tbxMenubez.Text = menübezeichnung;
            tbxPreis.Text = preis;
            rtbxBeschreibung.Text = beschreibung;


        }

        private void SpeisenBearbeiten_Load(object sender, EventArgs e)
        {

        }

        private void btnResZurück_Click(object sender, EventArgs e)
        {
            Main main = this.FindForm() as Main;
            if (main != null)
            {
                main.LoadControl(new BearbeitenSpeisekarte());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show($"Möchten Sie die Speise wirklich löschen?", 
                    "Bestätigung", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _speiseService.DeleteSpeise(int.Parse(lblSpeiseID.Text));
                    MessageBox.Show($"Die Speise mit der ID {int.Parse(lblSpeiseID.Text)} wurde Gelöscht");
                    Main main = this.FindForm() as Main;
                    if (main != null)
                    {

                        main.LoadControl(new BearbeitenSpeisekarte());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                _speiseService.AddSpeise(new Speise
                {
                    Speiseid = int.Parse(lblSpeiseID.Text),
                    Bezeichnung = tbxMenubez.Text,
                    Beschreibung = rtbxBeschreibung.Text,
                    Preis = preis
                });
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
