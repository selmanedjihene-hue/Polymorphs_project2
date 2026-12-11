using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphs_Project2.classes
{
    internal class HomeAppliance
    {
        
        
            public string applianceType { get; set; }
            public string id { get; set; }
            public string model { get; set; }
            public string brand { get; set; }
            public int price { get; set; }


            public HomeAppliance(string applianceType, string id, string model, string brand, int price)
            {
                this.applianceType = applianceType;
                this.id = id;
                this.model = model;
                this.brand = brand;
                this.price = price;
            }
                


    }
}
