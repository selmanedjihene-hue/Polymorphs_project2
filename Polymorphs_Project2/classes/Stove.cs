using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphs_Project2.classes
{
    internal class Stove : HomeAppliance
    {
        public int num_heaters { get; set; }
        public Boolean gas { get; set; }
        public Boolean oven { get; set; }
        public Stove(string applianceType, string id, string model, string brand, double price, 
            int num_heaters, Boolean gas, Boolean oven) :
            base(applianceType, id, model, brand, price)
        {
            this.num_heaters = num_heaters;
            this.gas = gas;
            this.oven = oven;
        }
    
    }
}
