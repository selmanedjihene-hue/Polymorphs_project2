using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphs_Project2.classes
{
    internal class TV : HomeAppliance
    {
        public int size { get; set; }
        public int respond_time { get; set; }
        
        public Boolean smart { get; set; }
        public TV(string applianceType, string id, string model, string brand, int price, int size, int respond_time, Boolean smart): 
            base(applianceType, id, model, brand, price)
        {

            this.size = size;
            this.respond_time = respond_time;
            this.smart = smart; 


        }

    }
}
