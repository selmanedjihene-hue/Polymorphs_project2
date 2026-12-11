using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphs_Project2.classes
{
    internal class Fridge: HomeAppliance
    {
        public int capacity { get; set; }
        public string electricity { get; set; }
        public int noise { get; set; }

        public Fridge(string applianceType, string id, string model, string brand, int price, int capacity, string electricity, int noise) :
            base(applianceType, id, model, brand, price)
        {
            this.capacity = capacity;
            this.electricity = electricity;
            this.noise = noise;
        }
    }
}
