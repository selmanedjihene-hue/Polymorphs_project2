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
            this.lbl_idTitle = new System.Windows.Forms.Label();
            this.lbl_brandTitle = new System.Windows.Forms.Label();
            this.lbl_modelTitle = new System.Windows.Forms.Label();
            this.lbl_priceTitle = new System.Windows.Forms.Label();
            this.lbl_idValue = new System.Windows.Forms.Label();
            this.lbl_brandValue = new System.Windows.Forms.Label();
            this.lbl_modelValue = new System.Windows.Forms.Label();
            this.lbl_priceValue = new System.Windows.Forms.Label();
            this.lbl_extra1 = new System.Windows.Forms.Label();
            this.lbl_extra2 = new System.Windows.Forms.Label();
            this.lbl_extra3 = new System.Windows.Forms.Label();
            this.grp_info.SuspendLayout();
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
            this.grp_info.Controls.Add(this.lbl_extra3);
            this.grp_info.Controls.Add(this.lbl_extra2);
            this.grp_info.Controls.Add(this.lbl_extra1);
            this.grp_info.Controls.Add(this.lbl_priceValue);
            this.grp_info.Controls.Add(this.lbl_modelValue);
            this.grp_info.Controls.Add(this.lbl_brandValue);
            this.grp_info.Controls.Add(this.lbl_idValue);
            this.grp_info.Controls.Add(this.lbl_priceTitle);
            this.grp_info.Controls.Add(this.lbl_modelTitle);
            this.grp_info.Controls.Add(this.lbl_brandTitle);
            this.grp_info.Controls.Add(this.lbl_idTitle);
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
            // lbl_idTitle
            // 
            this.lbl_idTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_idTitle.Location = new System.Drawing.Point(30, 60);
            this.lbl_idTitle.Name = "lbl_idTitle";
            this.lbl_idTitle.Size = new System.Drawing.Size(130, 40);
            this.lbl_idTitle.TabIndex = 0;
            this.lbl_idTitle.Text = "ID";
            // 
            // lbl_brandTitle
            // 
            this.lbl_brandTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_brandTitle.Location = new System.Drawing.Point(30, 160);
            this.lbl_brandTitle.Name = "lbl_brandTitle";
            this.lbl_brandTitle.Size = new System.Drawing.Size(130, 40);
            this.lbl_brandTitle.TabIndex = 1;
            this.lbl_brandTitle.Text = "Brand";
            // 
            // lbl_modelTitle
            // 
            this.lbl_modelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_modelTitle.Location = new System.Drawing.Point(30, 260);
            this.lbl_modelTitle.Name = "lbl_modelTitle";
            this.lbl_modelTitle.Size = new System.Drawing.Size(130, 40);
            this.lbl_modelTitle.TabIndex = 2;
            this.lbl_modelTitle.Text = "Model";
            // 
            // lbl_priceTitle
            // 
            this.lbl_priceTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_priceTitle.Location = new System.Drawing.Point(30, 360);
            this.lbl_priceTitle.Name = "lbl_priceTitle";
            this.lbl_priceTitle.Size = new System.Drawing.Size(130, 40);
            this.lbl_priceTitle.TabIndex = 3;
            this.lbl_priceTitle.Text = "Price";
            // 
            // lbl_idValue
            // 
            this.lbl_idValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_idValue.Location = new System.Drawing.Point(170, 60);
            this.lbl_idValue.Name = "lbl_idValue";
            this.lbl_idValue.Size = new System.Drawing.Size(220, 40);
            this.lbl_idValue.TabIndex = 4;
            this.lbl_idValue.Text = "";
            // 
            // lbl_brandValue
            // 
            this.lbl_brandValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_brandValue.Location = new System.Drawing.Point(170, 160);
            this.lbl_brandValue.Name = "lbl_brandValue";
            this.lbl_brandValue.Size = new System.Drawing.Size(220, 40);
            this.lbl_brandValue.TabIndex = 5;
            this.lbl_brandValue.Text = "";
            // 
            // lbl_modelValue
            // 
            this.lbl_modelValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_modelValue.Location = new System.Drawing.Point(170, 260);
            this.lbl_modelValue.Name = "lbl_modelValue";
            this.lbl_modelValue.Size = new System.Drawing.Size(220, 40);
            this.lbl_modelValue.TabIndex = 6;
            this.lbl_modelValue.Text = "";
            // 
            // lbl_priceValue
            // 
            this.lbl_priceValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_priceValue.Location = new System.Drawing.Point(170, 360);
            this.lbl_priceValue.Name = "lbl_priceValue";
            this.lbl_priceValue.Size = new System.Drawing.Size(220, 40);
            this.lbl_priceValue.TabIndex = 7;
            this.lbl_priceValue.Text = "";
            // 
            // lbl_extra1
            // 
            this.lbl_extra1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_extra1.Location = new System.Drawing.Point(400, 60);
            this.lbl_extra1.Name = "lbl_extra1";
            this.lbl_extra1.Size = new System.Drawing.Size(330, 40);
            this.lbl_extra1.TabIndex = 8;
            this.lbl_extra1.Text = "";
            // 
            // lbl_extra2
            // 
            this.lbl_extra2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_extra2.Location = new System.Drawing.Point(400, 160);
            this.lbl_extra2.Name = "lbl_extra2";
            this.lbl_extra2.Size = new System.Drawing.Size(330, 40);
            this.lbl_extra2.TabIndex = 9;
            this.lbl_extra2.Text = "";
            // 
            // lbl_extra3
            // 
            this.lbl_extra3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_extra3.Location = new System.Drawing.Point(400, 260);
            this.lbl_extra3.Name = "lbl_extra3";
            this.lbl_extra3.Size = new System.Drawing.Size(330, 40);
            this.lbl_extra3.TabIndex = 10;
            this.lbl_extra3.Text = "";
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
            this.grp_info.ResumeLayout(false);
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
        private System.Windows.Forms.Label lbl_idTitle;
        private System.Windows.Forms.Label lbl_brandTitle;
        private System.Windows.Forms.Label lbl_modelTitle;
        private System.Windows.Forms.Label lbl_priceTitle;
        private System.Windows.Forms.Label lbl_idValue;
        private System.Windows.Forms.Label lbl_brandValue;
        private System.Windows.Forms.Label lbl_modelValue;
        private System.Windows.Forms.Label lbl_priceValue;
        private System.Windows.Forms.Label lbl_extra1;
        private System.Windows.Forms.Label lbl_extra2;
        private System.Windows.Forms.Label lbl_extra3;
    }
}