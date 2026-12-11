namespace Polymorphs_Project2
{
    partial class Form3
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
            this.comboBox_type = new System.Windows.Forms.ComboBox();
            this.grpB_generalInfo = new System.Windows.Forms.GroupBox();
            this.btn_proceeed = new System.Windows.Forms.Button();
            this.lbl_type = new System.Windows.Forms.Label();
            this.lbl_id = new System.Windows.Forms.Label();
            this.lbl_model = new System.Windows.Forms.Label();
            this.lbl_brand = new System.Windows.Forms.Label();
            this.lbl_price = new System.Windows.Forms.Label();
            this.grpB_Addtv = new System.Windows.Forms.GroupBox();
            this.grpB_AddFridge = new System.Windows.Forms.GroupBox();
            this.grpB_AddStove = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_addtv = new System.Windows.Forms.Button();
            this.btn_AddFridge = new System.Windows.Forms.Button();
            this.btn_addStove = new System.Windows.Forms.Button();
            this.btn_back = new System.Windows.Forms.Button();
            this.textBox_id = new System.Windows.Forms.TextBox();
            this.textBox_model = new System.Windows.Forms.TextBox();
            this.textBox_brand = new System.Windows.Forms.TextBox();
            this.textBox_price = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.textBox_size = new System.Windows.Forms.TextBox();
            this.textBox_respondtime = new System.Windows.Forms.TextBox();
            this.textBox_capacity = new System.Windows.Forms.TextBox();
            this.textBox_electricity = new System.Windows.Forms.TextBox();
            this.textBox_noise = new System.Windows.Forms.TextBox();
            this.textBox_numberofheaters = new System.Windows.Forms.TextBox();
            this.checkBox_oven = new System.Windows.Forms.CheckBox();
            this.checkBox_gas = new System.Windows.Forms.CheckBox();
            this.grpB_generalInfo.SuspendLayout();
            this.grpB_Addtv.SuspendLayout();
            this.grpB_AddFridge.SuspendLayout();
            this.grpB_AddStove.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBox_type
            // 
            this.comboBox_type.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_type.FormattingEnabled = true;
            this.comboBox_type.Items.AddRange(new object[] {
            "TV",
            "Fridge",
            "Stove"});
            this.comboBox_type.Location = new System.Drawing.Point(155, 35);
            this.comboBox_type.Name = "comboBox_type";
            this.comboBox_type.Size = new System.Drawing.Size(186, 45);
            this.comboBox_type.TabIndex = 0;
            // 
            // grpB_generalInfo
            // 
            this.grpB_generalInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.grpB_generalInfo.Controls.Add(this.textBox_price);
            this.grpB_generalInfo.Controls.Add(this.textBox_brand);
            this.grpB_generalInfo.Controls.Add(this.textBox_model);
            this.grpB_generalInfo.Controls.Add(this.textBox_id);
            this.grpB_generalInfo.Controls.Add(this.lbl_price);
            this.grpB_generalInfo.Controls.Add(this.comboBox_type);
            this.grpB_generalInfo.Controls.Add(this.lbl_brand);
            this.grpB_generalInfo.Controls.Add(this.btn_proceeed);
            this.grpB_generalInfo.Controls.Add(this.lbl_model);
            this.grpB_generalInfo.Controls.Add(this.lbl_id);
            this.grpB_generalInfo.Controls.Add(this.lbl_type);
            this.grpB_generalInfo.Location = new System.Drawing.Point(16, 12);
            this.grpB_generalInfo.Name = "grpB_generalInfo";
            this.grpB_generalInfo.Size = new System.Drawing.Size(1339, 380);
            this.grpB_generalInfo.TabIndex = 1;
            this.grpB_generalInfo.TabStop = false;
            this.grpB_generalInfo.Text = "General Information";
            // 
            // btn_proceeed
            // 
            this.btn_proceeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_proceeed.Location = new System.Drawing.Point(33, 300);
            this.btn_proceeed.Name = "btn_proceeed";
            this.btn_proceeed.Size = new System.Drawing.Size(1287, 60);
            this.btn_proceeed.TabIndex = 2;
            this.btn_proceeed.Text = "Proceed";
            this.btn_proceeed.UseVisualStyleBackColor = true;
            // 
            // lbl_type
            // 
            this.lbl_type.AutoSize = true;
            this.lbl_type.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_type.Location = new System.Drawing.Point(11, 39);
            this.lbl_type.Name = "lbl_type";
            this.lbl_type.Size = new System.Drawing.Size(79, 29);
            this.lbl_type.TabIndex = 0;
            this.lbl_type.Text = "Type:";
            // 
            // lbl_id
            // 
            this.lbl_id.AutoSize = true;
            this.lbl_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_id.Location = new System.Drawing.Point(11, 123);
            this.lbl_id.Name = "lbl_id";
            this.lbl_id.Size = new System.Drawing.Size(45, 29);
            this.lbl_id.TabIndex = 1;
            this.lbl_id.Text = "ID:";
            // 
            // lbl_model
            // 
            this.lbl_model.AutoSize = true;
            this.lbl_model.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_model.Location = new System.Drawing.Point(11, 215);
            this.lbl_model.Name = "lbl_model";
            this.lbl_model.Size = new System.Drawing.Size(93, 29);
            this.lbl_model.TabIndex = 2;
            this.lbl_model.Text = "Model:";
            // 
            // lbl_brand
            // 
            this.lbl_brand.AutoSize = true;
            this.lbl_brand.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_brand.Location = new System.Drawing.Point(1027, 123);
            this.lbl_brand.Name = "lbl_brand";
            this.lbl_brand.Size = new System.Drawing.Size(89, 29);
            this.lbl_brand.TabIndex = 3;
            this.lbl_brand.Text = "Brand:";
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = true;
            this.lbl_price.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_price.Location = new System.Drawing.Point(1027, 215);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.Size = new System.Drawing.Size(81, 29);
            this.lbl_price.TabIndex = 4;
            this.lbl_price.Text = "Price:";
            // 
            // grpB_Addtv
            // 
            this.grpB_Addtv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grpB_Addtv.Controls.Add(this.textBox_respondtime);
            this.grpB_Addtv.Controls.Add(this.textBox_size);
            this.grpB_Addtv.Controls.Add(this.checkBox1);
            this.grpB_Addtv.Controls.Add(this.btn_addtv);
            this.grpB_Addtv.Controls.Add(this.label1);
            this.grpB_Addtv.Controls.Add(this.label2);
            this.grpB_Addtv.Controls.Add(this.label3);
            this.grpB_Addtv.Location = new System.Drawing.Point(16, 412);
            this.grpB_Addtv.Name = "grpB_Addtv";
            this.grpB_Addtv.Size = new System.Drawing.Size(415, 316);
            this.grpB_Addtv.TabIndex = 2;
            this.grpB_Addtv.TabStop = false;
            this.grpB_Addtv.Text = "Add TV";
            // 
            // grpB_AddFridge
            // 
            this.grpB_AddFridge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grpB_AddFridge.Controls.Add(this.textBox_noise);
            this.grpB_AddFridge.Controls.Add(this.textBox_electricity);
            this.grpB_AddFridge.Controls.Add(this.textBox_capacity);
            this.grpB_AddFridge.Controls.Add(this.btn_AddFridge);
            this.grpB_AddFridge.Controls.Add(this.label4);
            this.grpB_AddFridge.Controls.Add(this.label5);
            this.grpB_AddFridge.Controls.Add(this.label6);
            this.grpB_AddFridge.Location = new System.Drawing.Point(486, 412);
            this.grpB_AddFridge.Name = "grpB_AddFridge";
            this.grpB_AddFridge.Size = new System.Drawing.Size(406, 316);
            this.grpB_AddFridge.TabIndex = 3;
            this.grpB_AddFridge.TabStop = false;
            this.grpB_AddFridge.Text = "Add Fridge";
            // 
            // grpB_AddStove
            // 
            this.grpB_AddStove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grpB_AddStove.Controls.Add(this.checkBox_gas);
            this.grpB_AddStove.Controls.Add(this.checkBox_oven);
            this.grpB_AddStove.Controls.Add(this.textBox_numberofheaters);
            this.grpB_AddStove.Controls.Add(this.btn_addStove);
            this.grpB_AddStove.Controls.Add(this.label9);
            this.grpB_AddStove.Location = new System.Drawing.Point(956, 412);
            this.grpB_AddStove.Name = "grpB_AddStove";
            this.grpB_AddStove.Size = new System.Drawing.Size(399, 316);
            this.grpB_AddStove.TabIndex = 4;
            this.grpB_AddStove.TabStop = false;
            this.grpB_AddStove.Text = "Add Stove";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(48, 236);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 29);
            this.label1.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 29);
            this.label2.TabIndex = 9;
            this.label2.Text = "Respond Time:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(14, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 29);
            this.label3.TabIndex = 8;
            this.label3.Text = "Size:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(33, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 29);
            this.label4.TabIndex = 10;
            this.label4.Text = "Noise:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(19, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 29);
            this.label5.TabIndex = 9;
            this.label5.Text = "Electricity:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(19, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 29);
            this.label6.TabIndex = 8;
            this.label6.Text = "Capacity:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(97, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(233, 29);
            this.label9.TabIndex = 8;
            this.label9.Text = "Number of Heaters";
            // 
            // btn_addtv
            // 
            this.btn_addtv.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_addtv.Location = new System.Drawing.Point(16, 245);
            this.btn_addtv.Name = "btn_addtv";
            this.btn_addtv.Size = new System.Drawing.Size(357, 51);
            this.btn_addtv.TabIndex = 13;
            this.btn_addtv.Text = "Add TV";
            this.btn_addtv.UseVisualStyleBackColor = true;
            // 
            // btn_AddFridge
            // 
            this.btn_AddFridge.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_AddFridge.Location = new System.Drawing.Point(24, 245);
            this.btn_AddFridge.Name = "btn_AddFridge";
            this.btn_AddFridge.Size = new System.Drawing.Size(336, 51);
            this.btn_AddFridge.TabIndex = 14;
            this.btn_AddFridge.Text = "Add Fridge";
            this.btn_AddFridge.UseVisualStyleBackColor = true;
            // 
            // btn_addStove
            // 
            this.btn_addStove.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_addStove.Location = new System.Drawing.Point(22, 245);
            this.btn_addStove.Name = "btn_addStove";
            this.btn_addStove.Size = new System.Drawing.Size(358, 51);
            this.btn_addStove.TabIndex = 14;
            this.btn_addStove.Text = "Add Stove";
            this.btn_addStove.UseVisualStyleBackColor = true;
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_back.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.Location = new System.Drawing.Point(16, 745);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(1343, 63);
            this.btn_back.TabIndex = 5;
            this.btn_back.Text = "Back to Menu";
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // textBox_id
            // 
            this.textBox_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_id.Location = new System.Drawing.Point(155, 114);
            this.textBox_id.Name = "textBox_id";
            this.textBox_id.Size = new System.Drawing.Size(186, 44);
            this.textBox_id.TabIndex = 9;
            // 
            // textBox_model
            // 
            this.textBox_model.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_model.Location = new System.Drawing.Point(155, 206);
            this.textBox_model.Name = "textBox_model";
            this.textBox_model.Size = new System.Drawing.Size(186, 44);
            this.textBox_model.TabIndex = 10;
            // 
            // textBox_brand
            // 
            this.textBox_brand.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_brand.Location = new System.Drawing.Point(1152, 114);
            this.textBox_brand.Name = "textBox_brand";
            this.textBox_brand.Size = new System.Drawing.Size(140, 44);
            this.textBox_brand.TabIndex = 11;
            // 
            // textBox_price
            // 
            this.textBox_price.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_price.Location = new System.Drawing.Point(1152, 206);
            this.textBox_price.Name = "textBox_price";
            this.textBox_price.Size = new System.Drawing.Size(140, 44);
            this.textBox_price.TabIndex = 12;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(19, 189);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(113, 33);
            this.checkBox1.TabIndex = 15;
            this.checkBox1.Text = "Smart";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // textBox_size
            // 
            this.textBox_size.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_size.Location = new System.Drawing.Point(149, 35);
            this.textBox_size.Name = "textBox_size";
            this.textBox_size.Size = new System.Drawing.Size(217, 44);
            this.textBox_size.TabIndex = 16;
            // 
            // textBox_respondtime
            // 
            this.textBox_respondtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_respondtime.Location = new System.Drawing.Point(227, 100);
            this.textBox_respondtime.Name = "textBox_respondtime";
            this.textBox_respondtime.Size = new System.Drawing.Size(139, 44);
            this.textBox_respondtime.TabIndex = 17;
            this.textBox_respondtime.TextChanged += new System.EventHandler(this.textBox_respondtime_TextChanged);
            // 
            // textBox_capacity
            // 
            this.textBox_capacity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_capacity.Location = new System.Drawing.Point(183, 35);
            this.textBox_capacity.Name = "textBox_capacity";
            this.textBox_capacity.Size = new System.Drawing.Size(177, 44);
            this.textBox_capacity.TabIndex = 17;
            // 
            // textBox_electricity
            // 
            this.textBox_electricity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_electricity.Location = new System.Drawing.Point(183, 100);
            this.textBox_electricity.Name = "textBox_electricity";
            this.textBox_electricity.Size = new System.Drawing.Size(177, 44);
            this.textBox_electricity.TabIndex = 18;
            // 
            // textBox_noise
            // 
            this.textBox_noise.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_noise.Location = new System.Drawing.Point(183, 184);
            this.textBox_noise.Name = "textBox_noise";
            this.textBox_noise.Size = new System.Drawing.Size(177, 44);
            this.textBox_noise.TabIndex = 19;
            // 
            // textBox_numberofheaters
            // 
            this.textBox_numberofheaters.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_numberofheaters.Location = new System.Drawing.Point(78, 104);
            this.textBox_numberofheaters.Name = "textBox_numberofheaters";
            this.textBox_numberofheaters.Size = new System.Drawing.Size(274, 44);
            this.textBox_numberofheaters.TabIndex = 19;
            // 
            // checkBox_oven
            // 
            this.checkBox_oven.AutoSize = true;
            this.checkBox_oven.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_oven.Location = new System.Drawing.Point(62, 184);
            this.checkBox_oven.Name = "checkBox_oven";
            this.checkBox_oven.Size = new System.Drawing.Size(106, 33);
            this.checkBox_oven.TabIndex = 20;
            this.checkBox_oven.Text = "Oven";
            this.checkBox_oven.UseVisualStyleBackColor = true;
            // 
            // checkBox_gas
            // 
            this.checkBox_gas.AutoSize = true;
            this.checkBox_gas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_gas.Location = new System.Drawing.Point(280, 184);
            this.checkBox_gas.Name = "checkBox_gas";
            this.checkBox_gas.Size = new System.Drawing.Size(91, 33);
            this.checkBox_gas.TabIndex = 21;
            this.checkBox_gas.Text = "Gas";
            this.checkBox_gas.UseVisualStyleBackColor = true;
            this.checkBox_gas.CheckedChanged += new System.EventHandler(this.checkBox_gas_CheckedChanged);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1374, 829);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.grpB_AddStove);
            this.Controls.Add(this.grpB_AddFridge);
            this.Controls.Add(this.grpB_Addtv);
            this.Controls.Add(this.grpB_generalInfo);
            this.Name = "Form3";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Form3";
            this.grpB_generalInfo.ResumeLayout(false);
            this.grpB_generalInfo.PerformLayout();
            this.grpB_Addtv.ResumeLayout(false);
            this.grpB_Addtv.PerformLayout();
            this.grpB_AddFridge.ResumeLayout(false);
            this.grpB_AddFridge.PerformLayout();
            this.grpB_AddStove.ResumeLayout(false);
            this.grpB_AddStove.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox_type;
        private System.Windows.Forms.GroupBox grpB_generalInfo;
        private System.Windows.Forms.Label lbl_type;
        private System.Windows.Forms.Button btn_proceeed;
        private System.Windows.Forms.Label lbl_brand;
        private System.Windows.Forms.Label lbl_model;
        private System.Windows.Forms.Label lbl_id;
        private System.Windows.Forms.Label lbl_price;
        private System.Windows.Forms.GroupBox grpB_Addtv;
        private System.Windows.Forms.GroupBox grpB_AddFridge;
        private System.Windows.Forms.GroupBox grpB_AddStove;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btn_addtv;
        private System.Windows.Forms.Button btn_AddFridge;
        private System.Windows.Forms.Button btn_addStove;
        private System.Windows.Forms.Button btn_back;
        private System.Windows.Forms.TextBox textBox_price;
        private System.Windows.Forms.TextBox textBox_brand;
        private System.Windows.Forms.TextBox textBox_model;
        private System.Windows.Forms.TextBox textBox_id;
        private System.Windows.Forms.TextBox textBox_respondtime;
        private System.Windows.Forms.TextBox textBox_size;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox textBox_noise;
        private System.Windows.Forms.TextBox textBox_electricity;
        private System.Windows.Forms.TextBox textBox_capacity;
        private System.Windows.Forms.TextBox textBox_numberofheaters;
        private System.Windows.Forms.CheckBox checkBox_gas;
        private System.Windows.Forms.CheckBox checkBox_oven;
    }
}