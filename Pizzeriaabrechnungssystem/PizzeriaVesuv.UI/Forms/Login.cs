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

namespace Pizzeriaabrechnungssystem
{
    public partial class Login : Form
    {
        private readonly AuthService _authService;
        public Login()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
               _authService.Login(new Benutzer
                {
                    Benutzername = tbbenutzername.Text,
                    Passwordnonhash = tbpasswort.Text
                }); 

                Main main = new Main();
                main.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
