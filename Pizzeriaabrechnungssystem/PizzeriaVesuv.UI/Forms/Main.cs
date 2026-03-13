using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Tische;
using Pizzeriaabrechnungssystem.Forms.Speisekarte;
using Pizzeriaabrechnungssystem.Forms;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Models.Models_BuisnesLogic;

namespace Pizzeriaabrechnungssystem
{
    public partial class Main : Form
    {
        private readonly SlotService _slotService;
        public Main()
        {
            _slotService = SlotService.Instance;
            InitializeComponent();
        }


        public void LoadControl(UserControl control)
        {
            this.ActiveControl = null;
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }


        private void Main_Load(object sender, EventArgs e)
        {
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            labelTime.Text = DateTime.Now.ToString("HH:mm:ss dddd, MM/dd/yyyy");
            LoadControl(new Dashboard()); 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnGäste_Click(object sender, EventArgs e)
        {
            LoadControl(new GastVerwaltung());
            
        }

        private void btnTische_Click(object sender, EventArgs e)
        {
            LoadControl(new TischeVerwalten());
        }

        private void btnMitarbeiter_Click(object sender, EventArgs e)
        {
            LoadControl(new MitarbeiterVerwaltung());
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoadControl(new Speisekarte());
        }

        private void btnReservierungüberblick_Click(object sender, EventArgs e)
        {
            LoadControl(new Pizzeriaabrechnungssystem.Forms.Reservierungüberblick());
        }



        private void btnUmsaetze_Click(object sender, EventArgs e)
        {
            LoadControl(new btnGast());
        }

        private void btnNeueReservierungen_Click(object sender, EventArgs e)
        {
           LoadControl(new NeueReservierungen());
        }

        private void labelTime_Click(object sender, EventArgs e)
        {
            
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {

            labelTime.Text = DateTime.Now.ToString("HH:mm:ss dddd, dd/MM/yyyy");

            int hour = DateTime.Now.Hour;


            labelSlot.Text = _slotService.GetSlot();
        }


        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTischübersicht_Click(object sender, EventArgs e)
        {
            LoadControl(new Tischübersicht());
        }

        private void btnAbmelden_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }

        private void btnRechnungen_Click(object sender, EventArgs e)
        {
            LoadControl(new Pizzeriaabrechnungssystem.Forms.Rechnungen.Rechnungen());
        }

        private void btnEinstellungen_Click(object sender, EventArgs e)
        {
            if (panelContent.Controls.Count > 1)
                return;

            Einstellungen einstellungen = new Einstellungen();
            einstellungen.Dock = DockStyle.Fill;
            panelContent.Controls.Add(einstellungen);
            einstellungen.BringToFront();
        }

        private void btnBestellungen_Click(object sender, EventArgs e)
        {
            LoadControl(new Pizzeriaabrechnungssystem.Forms.BestellungenErfassen.Bestellungen());
        }
    }
}
