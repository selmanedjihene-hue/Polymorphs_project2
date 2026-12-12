using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Polymorphs_Project2.classes;
namespace Polymorphs_Project2
{
    public partial class Form2 : Form
    {
        private readonly FileManager fileManager = new FileManager();
        private List<HomeAppliance> currentFilteredProducts = new List<HomeAppliance>();

        public Form2()
        {
            InitializeComponent();

            btn_show.Click += btn_show_Click;
            btn_ShowInfo.Click += btn_ShowInfo_Click;
        }

        private void btn_show_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedType = cmbB1.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(selectedType))
                {
                    MessageBox.Show("Please select a product type (TV, Fridge, or Stove).");
                    return;
                }

                List<HomeAppliance> allProducts = fileManager.LoadProducts();
                currentFilteredProducts = new List<HomeAppliance>();
                lst_products.Items.Clear();

                foreach (HomeAppliance item in allProducts)
                {
                    if (item.applianceType == selectedType)
                    {
                        currentFilteredProducts.Add(item);
                        lst_products.Items.Add(item.id + " - " + item.brand + " " + item.model);
                    }
                }

                if (currentFilteredProducts.Count == 0)
                {
                    MessageBox.Show("No products found for " + selectedType + ".");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error showing products: " + ex.Message);
            }
        }

        private void btn_ShowInfo_Click(object sender, EventArgs e)
        {
            try
            {
                int index = lst_products.SelectedIndex;
                if (index < 0 || index >= currentFilteredProducts.Count)
                {
                    MessageBox.Show("Please select a product from the list first.");
                    return;
                }

                HomeAppliance selectedProduct = currentFilteredProducts[index];
                string details =
                    "Type: " + selectedProduct.applianceType + Environment.NewLine +
                    "ID: " + selectedProduct.id + Environment.NewLine +
                    "Brand: " + selectedProduct.brand + Environment.NewLine +
                    "Model: " + selectedProduct.model + Environment.NewLine +
                    "Price: " + selectedProduct.price;

                if (selectedProduct is TV tv)
                {
                    details += Environment.NewLine +
                        "Size: " + tv.size + Environment.NewLine +
                        "Respond Time: " + tv.respond_time + Environment.NewLine +
                        "Smart: " + tv.smart;
                }
                else if (selectedProduct is Fridge fridge)
                {
                    details += Environment.NewLine +
                        "Capacity: " + fridge.capacity + Environment.NewLine +
                        "Electricity: " + fridge.electricity + Environment.NewLine +
                        "Noise: " + fridge.noise;
                }
                else if (selectedProduct is Stove stove)
                {
                    details += Environment.NewLine +
                        "Number of Heaters: " + stove.num_heaters + Environment.NewLine +
                        "Gas: " + stove.gas + Environment.NewLine +
                        "Oven: " + stove.oven;
                }

                MessageBox.Show(details, grp_info.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying information: " + ex.Message);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void btn_MainMenu_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}