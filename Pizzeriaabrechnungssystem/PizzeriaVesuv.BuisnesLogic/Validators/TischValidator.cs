using PizzeriaVesuv.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzeriaVesuv.BuisnesLogic.Validators
{
    public class TischValidator
    {
     public void Validate(Tisch tisch) 
        {
            // Tisch-Daten
            if (string.IsNullOrWhiteSpace(tisch.Lage))
                throw new Exception("Lage darf nicht leer sein.");
        }   
    }
}
