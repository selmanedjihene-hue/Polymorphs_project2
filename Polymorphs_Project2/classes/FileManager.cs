
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Polymorphs_Project2.classes
{
    internal class FileManager
    {
        private readonly string filePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "products.txt"
        );

        public FileManager()
        {
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }
        }

        public bool SaveProduct(HomeAppliance product)
        {
            try
            {
                if (product == null)
                {
                    throw new ArgumentNullException(nameof(product));
                }

                string productData = "";

                if (product is TV)
                {
                    TV tv = (TV)product;

                    productData = "TV|" + tv.id + "|" + tv.model + "|" +
                        tv.brand + "|" + tv.price + "|" + tv.size + "|" +
                        tv.respond_time + "|" + tv.smart;
                }
                else if (product is Fridge)
                {
                    Fridge fridge = (Fridge)product;

                    productData = "Fridge|" + fridge.id + "|" +
                        fridge.model + "|" + fridge.brand + "|" +
                        fridge.price + "|" + fridge.capacity + "|" +
                        fridge.electricity + "|" + fridge.noise;
                }
                else if (product is Stove)
                {
                    Stove stove = (Stove)product;

                    productData = "Stove|" + stove.id + "|" +
                        stove.model + "|" + stove.brand + "|" +
                        stove.price + "|" + stove.num_heaters + "|" +
                        stove.gas + "|" + stove.oven;
                }
                else
                {
                    throw new Exception("Unknown product type");
                }

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine(productData);
                    writer.Flush();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving product: " + ex.Message);
                return false;
            }
        }

        public List<HomeAppliance> LoadProducts()
        {
            List<HomeAppliance> products = new List<HomeAppliance>();

            try
            {
                FileStream fs = new FileStream(
                    filePath, FileMode.Open, FileAccess.Read);

                StreamReader sr = new StreamReader(fs);

                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length != 8)
                    {
                        continue;
                    }

                    if (data[0] == "TV")
                    {
                        TV tv = new TV(
                            "TV", data[1], data[2], data[3],
                            int.Parse(data[4]), int.Parse(data[5]),
                            int.Parse(data[6]), bool.Parse(data[7]));

                        products.Add(tv);
                    }
                    else if (data[0] == "Fridge")
                    {
                        Fridge fridge = new Fridge(
                            "Fridge", data[1], data[2], data[3],
                            int.Parse(data[4]), int.Parse(data[5]),
                            data[6], int.Parse(data[7]));

                        products.Add(fridge);
                    }
                    else if (data[0] == "Stove")
                    {
                        Stove stove = new Stove(
                            "Stove", data[1], data[2], data[3],
                            int.Parse(data[4]), int.Parse(data[5]),
                            bool.Parse(data[6]), bool.Parse(data[7]));

                        products.Add(stove);
                    }
                }

                sr.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading products: " + ex.Message);
            }

            return products;
        }
    }
}
