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
using  PizzeriaVesuv.BuisnesLogic;
using PizzeriaVesuv.BuisnesLogic.Services;
using PizzeriaVesuv.Entities;
using PizzeriaVesuv.Models.Models_BuisnesLogic;
using PizzeriaVesuv.Models.Models_DataAcces;


namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class BestelNeuGast : UserControl
    {
        private readonly Tisch _tisch;
        public readonly GastService _gastService;
        public readonly SlotService _slotService;
        
        public BestelNeuGast(Tisch tisch)
        {
            _tisch = tisch;  
            _gastService = new GastService();
            _slotService = SlotService.Instance;
            InitializeComponent();
        }

        private void BestelNeuGast_Load(object sender, EventArgs e)
        {

        }

        private void btnBestZurück_Click(object sender, EventArgs e)
        {

            Main main = this.FindForm() as Main;

            if (main != null)
            {
                main.LoadControl(new BestellungenGast(_tisch));
            }
        }

        private void btnBestWeiter_Click(object sender, EventArgs e)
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

                
                // Load form für den nächsten schritt
                Main main = this.FindForm() as Main;

                if (main != null)
                {
                    main.LoadControl(new CheckInDialog(new CheckInEingabe
                    {
                        TischNr = _tisch.Tischnr,
                        GastId  = id,
                        GastName  = _gastService.GetVorAndNachnameById(id),
                        Datum =  DateTime.Now,
                        Slot = _slotService.GetSlotInt()
                    }));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
