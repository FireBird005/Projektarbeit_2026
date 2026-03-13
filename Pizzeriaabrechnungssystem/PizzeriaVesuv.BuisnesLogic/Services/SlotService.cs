using System.Text;
using System.Threading.Tasks;
using System.Data;
using System;
using System.Collections.Generic;

namespace PizzeriaVesuv.BuisnesLogic.Services
{
    public class SlotService
    {
        private static SlotService _instance;
        public static SlotService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new SlotService();
                return _instance;
            }
        }
        private SlotService() { }

        public int? SlotOverride { get; set; } = null;

        public string GetSlot()
        {
            if (SlotOverride.HasValue)
            {
                switch (SlotOverride.Value)
                {
                    case 1: return "Slot 1";
                    case 2: return "Slot 2";
                    case 3: return "Slot 3";
                    case 4: return "Slot 4";
                    default: return "Geschlossen";
                }
            }

            int hour = DateTime.Now.Hour;
            if (hour >= 11 && hour < 13) return "Slot 1";
            if (hour >= 13 && hour < 15) return "Slot 2";
            if (hour >= 17 && hour < 19) return "Slot 3";
            if (hour >= 19 && hour < 21) return "Slot 4";
            return "Geschlossen";
        }

        public int GetSlotInt()
        {
            switch (GetSlot())
            {
                case "Slot 1": return 1;
                case "Slot 2": return 2;
                case "Slot 3": return 3;
                case "Slot 4": return 4;
                default:       return 0;
            }
        }

        public DateTime GetCurrentDate() => DateTime.Today;
    }
}