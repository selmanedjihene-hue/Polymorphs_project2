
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
    public enum ApplianceType
    {
        TV,
        Fridge,
        Stove
    }

    public partial class Form3 : Form
    {
        private readonly FileManager fileManager = new FileManager();

        // Event triggered after a product is successfully saved
        public event EventHandler<string> ProductAdded;

        public Form3()
        {
            InitializeComponent();
            this.FormClosed += CloseProgram;

            SetProductPanelsEnabled(false, false, false);

            btn_proceeed.Click += btn_proceeed_Click;
            btn_addtv.Click += btn_addtv_Click;
            btn_AddFridge.Click += btn_AddFridge_Click;
            btn_addStove.Click += btn_addStove_Click;

            ProductAdded += OnProductAdded;
        }

        private void OnProductAdded(object sender, string productName)
        {
            MessageBox.Show(productName + " Added to the Products!");
        }

        private void SetProductPanelsEnabled(bool showTv, bool showFridge, bool showStove)
        {
            grpB_Addtv.Enabled = showTv;
            grpB_AddFridge.Enabled = showFridge;
            grpB_AddStove.Enabled = showStove;
        }

        private void btn_proceeed_Click(object sender, EventArgs e)
        {
            try
            {
                string selected = comboBox_type.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selected) ||
                    !Enum.TryParse(selected, out ApplianceType selectedType))
                {
                    MessageBox.Show("Please select a valid product type (TV, Fridge, or Stove).");
                    return;
                }

                switch (selectedType)
                {
                    case ApplianceType.TV:
                        SetProductPanelsEnabled(true, false, false);
                        break;

                    case ApplianceType.Fridge:
                        SetProductPanelsEnabled(false, true, false);
                        break;

                    case ApplianceType.Stove:
                        SetProductPanelsEnabled(false, false, true);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting type: " + ex.Message);
            }
            finally
            {
                comboBox_type.Refresh();
            }
        }

        private void btn_addtv_Click(object sender, EventArgs e)
        {
            try
            {
                TV tv = new TV(
                    ApplianceType.TV.ToString(),
                    textBox_id.Text,
                    textBox_model.Text,
                    textBox_brand.Text,
                    int.Parse(textBox_price.Text),
                    int.Parse(textBox_size.Text),
                    int.Parse(textBox_respondtime.Text),
                    checkBox1.Checked
                );

                if (fileManager.SaveProduct(tv))
                {
                    ProductAdded?.Invoke(this, "TV");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding TV: " + ex.Message);
            }
            finally
            {
                btn_addtv.Enabled = true;
            }
        }

        private void btn_AddFridge_Click(object sender, EventArgs e)
        {
            try
            {
                Fridge fridge = new Fridge(
                    ApplianceType.Fridge.ToString(),
                    textBox_id.Text,
                    textBox_model.Text,
                    textBox_brand.Text,
                    int.Parse(textBox_price.Text),
                    int.Parse(textBox_capacity.Text),
                    textBox_electricity.Text,
                    int.Parse(textBox_noise.Text)
                );

                if (fileManager.SaveProduct(fridge))
                {
                    ProductAdded?.Invoke(this, "Fridge");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding Fridge: " + ex.Message);
            }
            finally
            {
                btn_AddFridge.Enabled = true;
            }
        }

        private void btn_addStove_Click(object sender, EventArgs e)
        {
            try
            {
                Stove stove = new Stove(
                    ApplianceType.Stove.ToString(),
                    textBox_id.Text,
                    textBox_model.Text,
                    textBox_brand.Text,
                    int.Parse(textBox_price.Text),
                    int.Parse(textBox_numberofheaters.Text),
                    checkBox_gas.Checked,
                    checkBox_oven.Checked
                );

                if (fileManager.SaveProduct(stove))
                {
                    ProductAdded?.Invoke(this, "Stove");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding Stove: " + ex.Message);
            }
            finally
            {
                btn_addStove.Enabled = true;
            }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void textBox_respondtime_TextChanged(object sender, EventArgs e)
        {
        }

        private void checkBox_gas_CheckedChanged(object sender, EventArgs e)
        {
        }

        // When a window is closed with X, close the whole program
        private void CloseProgram(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
