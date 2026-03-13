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

namespace Pizzeriaabrechnungssystem.Forms
{
    public partial class Einstellungen : UserControl
    {
        private readonly SlotService _slotService;
        public Einstellungen()
        {
            _slotService = SlotService.Instance;
            InitializeComponent();
            
            // Dropdown befüllen
            comboBoxSlot. Items.AddRange(new[] {
                "Automatik", "Slot 1", "Slot 2", "Slot 3", "Slot 4", "Geschlossen"
            });
            comboBoxSlot.SelectedIndex = 0; // Standardmäßig Automatik
        }

        private void btnAbbrechen_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }

        private void comboBoxSlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxSlot.SelectedItem?.ToString())
            {
                case "Automatik":    _slotService.SlotOverride = null; break;
                case "Slot 1":       _slotService.SlotOverride = 1;    break;
                case "Slot 2":       _slotService.SlotOverride = 2;    break;
                case "Slot 3":       _slotService.SlotOverride = 3;    break;
                case "Slot 4":       _slotService.SlotOverride = 4;    break;
                case "Geschlossen":  _slotService.SlotOverride = 0;    break;
            }
        }
    }
}
