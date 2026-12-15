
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
    public partial class Form3 : Form
    {
        FileManager fileManager = new FileManager();

        public Form3()
        {
            InitializeComponent();
            btn_proceeed.Click += btn_proceeed_Click;
            btn_addtv.Click += btn_addtv_Click;
            btn_AddFridge.Click += btn_AddFridge_Click;
            btn_addStove.Click += btn_addStove_Click;

            this.FormClosed += CloseProgram;

            
            grpB_Addtv.Enabled = false;
            grpB_AddFridge.Enabled = false;
            grpB_AddStove.Enabled = false;
        }


        private void btn_proceeed_Click(object sender, EventArgs e)
        {
            grpB_Addtv.Enabled = false;
            grpB_AddFridge.Enabled = false;
            grpB_AddStove.Enabled = false;

            if (comboBox_type.Text == "TV")
            {
                grpB_Addtv.Enabled = true;
            }
            else if (comboBox_type.Text == "Fridge")
            {
                grpB_AddFridge.Enabled = true;
            }
            else if (comboBox_type.Text == "Stove")
            {
                grpB_AddStove.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please select a product type.");
            }
        }


        private void btn_addtv_Click(object sender, EventArgs e)
        {
            try
            {
                TV tv = new TV(
                    "TV",
                    textBox_id.Text,
                    textBox_model.Text,
                    textBox_brand.Text,
                    Convert.ToDouble(textBox_price.Text),
                    Convert.ToDouble(textBox_size.Text),
                    Convert.ToDouble(textBox_respondtime.Text),
                    checkBox1.Checked
                );

                if (fileManager.SaveProduct(tv))
                {
                    MessageBox.Show("TV Added to the Products!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding TV: " + ex.Message);
            }
        }

        
        private void btn_AddFridge_Click(object sender, EventArgs e)
        {
            try
            {

                Fridge fridge = new Fridge(
                    "Fridge",
                    textBox_id.Text,
                    textBox_model.Text,
                    textBox_brand.Text,
                    Convert.ToDouble(textBox_price.Text),
                    Convert.ToDouble(textBox_capacity.Text),
                    textBox_electricity.Text,
                    Convert.ToDouble(textBox_noise.Text)
                );

                if (fileManager.SaveProduct(fridge))
                {
                    MessageBox.Show("Fridge Added to the Products!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding Fridge: " + ex.Message);
            }
        }

        
        private void btn_addStove_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_id.Text == "" ||
                    textBox_model.Text == "" ||
                    textBox_brand.Text == "" ||
                    textBox_price.Text == "" ||
                    textBox_capacity.Text == "" ||
                    textBox_electricity.Text == "" ||
                    textBox_noise.Text == "")
                {
                    MessageBox.Show("Error adding Fridge: Please fill in all fields.");
                    return;
                }
                Stove stove = new Stove(
                    "Stove",
                    textBox_id.Text,
                    textBox_model.Text,
                    textBox_brand.Text,
                    Convert.ToDouble(textBox_price.Text),
                    Convert.ToInt32(textBox_numberofheaters.Text),
                    checkBox_gas.Checked,
                    checkBox_oven.Checked
                );

                if (fileManager.SaveProduct(stove))
                {
                    MessageBox.Show("Stove Added to the Products!");
                }
            }
           

            catch (Exception ex)
            {
                MessageBox.Show("Error adding Stove: " + ex.Message);
            }
        }

        
        private void btn_back_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void CloseProgram(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

