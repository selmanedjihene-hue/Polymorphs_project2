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

        // separate list for each product type
        private List<TV> tvList = new List<TV>();
        private List<Fridge> fridgeList = new List<Fridge>();
        private List<Stove> stoveList = new List<Stove>();

        // type that is shown in the listBox right now
        private string shownType = "";

        public Form2()
        {
            InitializeComponent();
            this.FormClosed += CloseProgram;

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

                // read the file and put every product into its own list
                List<HomeAppliance> allProducts = fileManager.LoadProducts();
                tvList.Clear();
                fridgeList.Clear();
                stoveList.Clear();

                foreach (HomeAppliance item in allProducts)
                {
                    if (item is TV)
                    {
                        tvList.Add((TV)item);
                    }
                    else if (item is Fridge)
                    {
                        fridgeList.Add((Fridge)item);
                    }
                    else if (item is Stove)
                    {
                        stoveList.Add((Stove)item);
                    }
                }

                lst_products.Items.Clear();
                ClearInfo();
                shownType = selectedType;

                if (selectedType == "TV")
                {
                    foreach (TV tv in tvList)
                    {
                        lst_products.Items.Add(tv.brand + ": " + tv.model);
                    }
                }
                else if (selectedType == "Fridge")
                {
                    foreach (Fridge fridge in fridgeList)
                    {
                        lst_products.Items.Add(fridge.brand + ": " + fridge.model);
                    }
                }
                else if (selectedType == "Stove")
                {
                    foreach (Stove stove in stoveList)
                    {
                        lst_products.Items.Add(stove.brand + ": " + stove.model);
                    }
                }

                if (lst_products.Items.Count == 0)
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
                if (index < 0)
                {
                    MessageBox.Show("Please select a product from the list first.");
                    return;
                }

                if (shownType == "TV")
                {
                    TV tv = tvList[index];
                    ShowGeneralInfo(tv);
                    lbl_extra1.Text = "Smart: " + tv.smart;
                    lbl_extra2.Text = "Size: " + tv.size;
                    lbl_extra3.Text = "Response Time: " + tv.respond_time;
                }
                else if (shownType == "Fridge")
                {
                    Fridge fridge = fridgeList[index];
                    ShowGeneralInfo(fridge);
                    lbl_extra1.Text = "Capacity: " + fridge.capacity;
                    lbl_extra2.Text = "Electricity: " + fridge.electricity;
                    lbl_extra3.Text = "Noise: " + fridge.noise;
                }
                else if (shownType == "Stove")
                {
                    Stove stove = stoveList[index];
                    ShowGeneralInfo(stove);
                    lbl_extra1.Text = "Number of Heaters: " + stove.num_heaters;
                    lbl_extra2.Text = "Gas: " + stove.gas;
                    lbl_extra3.Text = "Oven: " + stove.oven;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying information: " + ex.Message);
            }
        }

        // shows the fields that every product has (from the base class)
        private void ShowGeneralInfo(HomeAppliance product)
        {
            lbl_idValue.Text = product.id;
            lbl_brandValue.Text = product.brand;
            lbl_modelValue.Text = product.model;
            lbl_priceValue.Text = product.price.ToString();
        }

        private void ClearInfo()
        {
            lbl_idValue.Text = "";
            lbl_brandValue.Text = "";
            lbl_modelValue.Text = "";
            lbl_priceValue.Text = "";
            lbl_extra1.Text = "";
            lbl_extra2.Text = "";
            lbl_extra3.Text = "";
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

        // when a window is closed with X, close the whole program
        // (other windows are only hidden, so they would keep running)
        private void CloseProgram(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}