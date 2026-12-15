using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphs_Project2.classes
{
    internal class Fridge: HomeAppliance
    {
        public double capacity { get; set; }
        public string electricity { get; set; }
        public double noise { get; set; }

        public Fridge(string applianceType, string id, string model, string brand, double price, 
            double capacity, string electricity, double noise) :
            base(applianceType, id, model, brand, price)
        {
            this.capacity = capacity;
            this.electricity = electricity;
            this.noise = noise;
        }
    }
}
