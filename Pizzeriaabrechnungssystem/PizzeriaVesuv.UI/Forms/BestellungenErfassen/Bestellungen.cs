using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models;

namespace Pizzeriaabrechnungssystem.Forms.BestellungenErfassen
{
    public partial class Bestellungen : UserControl
    {
        private BestellungService _bestellungService;
        public Bestellungen()
        {
            _bestellungService = new BestellungService();
            InitializeComponent();
        }

        private void Bestellungen_Load(object sender, EventArgs e)
        {
            dgvBestellungen.Rows.Clear();
            var positionen = _bestellungService.GetKüchenansicht();
            dgvBestellungen.DataSource = positionen;

        }
    }
}
