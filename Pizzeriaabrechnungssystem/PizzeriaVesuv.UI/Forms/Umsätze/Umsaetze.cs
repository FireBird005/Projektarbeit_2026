using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pizzeriaabrechnungssystem.Forms.Umsätze;
namespace Pizzeriaabrechnungssystem
{
    public partial class btnGast : UserControl
    {
        public btnGast()
        {
            InitializeComponent();
            LoadControl(new UGast());
        }

        private void LoadControl(UserControl uc)
        {
            panelUmsätze.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelUmsätze.Controls.Add(uc);
        }
        private void btnHaupt_Click(object sender, EventArgs e)
        {
            LoadControl(new UGast());
        }

        private void btnMitarbeiter_Click(object sender, EventArgs e)
        {
            LoadControl(new UMitarbeiter());
        }

        private void btnTisch_Click(object sender, EventArgs e)
        {
            LoadControl(new UTisch());
        }

        private void btnGesamt_Click(object sender, EventArgs e)
        {
            LoadControl(new GesamtUmsatzanalyse());

        }

        private void panelUmsätze_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}