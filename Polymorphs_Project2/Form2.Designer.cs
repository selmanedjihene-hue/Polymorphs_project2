namespace Polymorphs_Project2
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_MainMenu = new System.Windows.Forms.Button();
            this.btn_show = new System.Windows.Forms.Button();
            this.btn_ShowInfo = new System.Windows.Forms.Button();
            this.cmbB1 = new System.Windows.Forms.ComboBox();
            this.lst_products = new System.Windows.Forms.ListBox();
            this.grp_info = new System.Windows.Forms.GroupBox();
            this.lbl_ShowProduct = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_MainMenu
            // 
            this.btn_MainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_MainMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MainMenu.Location = new System.Drawing.Point(1072, 121);
            this.btn_MainMenu.Name = "btn_MainMenu";
            this.btn_MainMenu.Size = new System.Drawing.Size(274, 67);
            this.btn_MainMenu.TabIndex = 0;
            this.btn_MainMenu.Text = "Main Menu";
            this.btn_MainMenu.UseVisualStyleBackColor = false;
            this.btn_MainMenu.Click += new System.EventHandler(this.btn_MainMenu_Click);
            // 
            // btn_show
            // 
            this.btn_show.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_show.Location = new System.Drawing.Point(331, 125);
            this.btn_show.Name = "btn_show";
            this.btn_show.Size = new System.Drawing.Size(194, 63);
            this.btn_show.TabIndex = 1;
            this.btn_show.Text = "Show";
            this.btn_show.UseVisualStyleBackColor = true;
            // 
            // btn_ShowInfo
            // 
            this.btn_ShowInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ShowInfo.Location = new System.Drawing.Point(22, 702);
            this.btn_ShowInfo.Name = "btn_ShowInfo";
            this.btn_ShowInfo.Size = new System.Drawing.Size(503, 60);
            this.btn_ShowInfo.TabIndex = 2;
            this.btn_ShowInfo.Text = "Show Information";
            this.btn_ShowInfo.UseVisualStyleBackColor = true;
            // 
            // cmbB1
            // 
            this.cmbB1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbB1.FormattingEnabled = true;
            this.cmbB1.ItemHeight = 55;
            this.cmbB1.Items.AddRange(new object[] {
            "TV",
            "Fridge",
            "Stove"});
            this.cmbB1.Location = new System.Drawing.Point(22, 127);
            this.cmbB1.Name = "cmbB1";
            this.cmbB1.Size = new System.Drawing.Size(277, 63);
            this.cmbB1.TabIndex = 3;
            // 
            // lst_products
            // 
            this.lst_products.FormattingEnabled = true;
            this.lst_products.ItemHeight = 25;
            this.lst_products.Location = new System.Drawing.Point(22, 215);
            this.lst_products.Name = "lst_products";
            this.lst_products.Size = new System.Drawing.Size(503, 454);
            this.lst_products.TabIndex = 4;
            // 
            // grp_info
            // 
            this.grp_info.Font = new System.Drawing.Font("Microsoft Tai Le", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_info.Location = new System.Drawing.Point(582, 215);
            this.grp_info.Name = "grp_info";
            this.grp_info.Size = new System.Drawing.Size(764, 547);
            this.grp_info.TabIndex = 5;
            this.grp_info.TabStop = false;
            this.grp_info.Text = "Information";
            this.grp_info.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // lbl_ShowProduct
            // 
            this.lbl_ShowProduct.AutoSize = true;
            this.lbl_ShowProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ShowProduct.Location = new System.Drawing.Point(495, 35);
            this.lbl_ShowProduct.Name = "lbl_ShowProduct";
            this.lbl_ShowProduct.Size = new System.Drawing.Size(366, 61);
            this.lbl_ShowProduct.TabIndex = 6;
            this.lbl_ShowProduct.Text = "Show Product";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1374, 829);
            this.Controls.Add(this.lbl_ShowProduct);
            this.Controls.Add(this.grp_info);
            this.Controls.Add(this.lst_products);
            this.Controls.Add(this.cmbB1);
            this.Controls.Add(this.btn_ShowInfo);
            this.Controls.Add(this.btn_show);
            this.Controls.Add(this.btn_MainMenu);
            this.Name = "Form2";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_MainMenu;
        private System.Windows.Forms.Button btn_show;
        private System.Windows.Forms.Button btn_ShowInfo;
        private System.Windows.Forms.ComboBox cmbB1;
        private System.Windows.Forms.ListBox lst_products;
        private System.Windows.Forms.GroupBox grp_info;
        private System.Windows.Forms.Label lbl_ShowProduct;
    }
}