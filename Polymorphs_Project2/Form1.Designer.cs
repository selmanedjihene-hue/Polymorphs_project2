namespace Polymorphs_Project2
{
    partial class Form1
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
            this.lbl_name = new System.Windows.Forms.Label();
            this.lbl_ourgroup = new System.Windows.Forms.Label();
            this.btn_AddProducts = new System.Windows.Forms.Button();
            this.lbl_menu = new System.Windows.Forms.Label();
            this.btn_SeeProducts = new System.Windows.Forms.Button();
            this.btn_exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.Location = new System.Drawing.Point(103, 78);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(400, 37);
            this.lbl_name.TabIndex = 0;
            this.lbl_name.Text = "My Home Applicant Shop";
            // 
            // lbl_ourgroup
            // 
            this.lbl_ourgroup.AutoSize = true;
            this.lbl_ourgroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ourgroup.Location = new System.Drawing.Point(105, 611);
            this.lbl_ourgroup.Name = "lbl_ourgroup";
            this.lbl_ourgroup.Size = new System.Drawing.Size(398, 29);
            this.lbl_ourgroup.TabIndex = 1;
            this.lbl_ourgroup.Text = "Developed by Group Polymorphs";
            // 
            // btn_AddProducts
            // 
            this.btn_AddProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_AddProducts.Location = new System.Drawing.Point(110, 240);
            this.btn_AddProducts.Name = "btn_AddProducts";
            this.btn_AddProducts.Size = new System.Drawing.Size(393, 66);
            this.btn_AddProducts.TabIndex = 2;
            this.btn_AddProducts.Text = "Add Products";
            this.btn_AddProducts.UseVisualStyleBackColor = true;
            this.btn_AddProducts.Click += new System.EventHandler(this.btn_AddProducts_Click);
            // 
            // lbl_menu
            // 
            this.lbl_menu.AutoSize = true;
            this.lbl_menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_menu.Location = new System.Drawing.Point(204, 157);
            this.lbl_menu.Name = "lbl_menu";
            this.lbl_menu.Size = new System.Drawing.Size(183, 37);
            this.lbl_menu.TabIndex = 3;
            this.lbl_menu.Text = "Main Menu";
            // 
            // btn_SeeProducts
            // 
            this.btn_SeeProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SeeProducts.Location = new System.Drawing.Point(110, 346);
            this.btn_SeeProducts.Name = "btn_SeeProducts";
            this.btn_SeeProducts.Size = new System.Drawing.Size(393, 66);
            this.btn_SeeProducts.TabIndex = 4;
            this.btn_SeeProducts.Text = "See Products";
            this.btn_SeeProducts.UseVisualStyleBackColor = true;
            this.btn_SeeProducts.Click += new System.EventHandler(this.btn_SeeProducts_Click);
            // 
            // btn_exit
            // 
            this.btn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_exit.Location = new System.Drawing.Point(110, 496);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(393, 66);
            this.btn_exit.TabIndex = 5;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(621, 670);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.btn_SeeProducts);
            this.Controls.Add(this.lbl_menu);
            this.Controls.Add(this.btn_AddProducts);
            this.Controls.Add(this.lbl_ourgroup);
            this.Controls.Add(this.lbl_name);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Label lbl_ourgroup;
        private System.Windows.Forms.Button btn_AddProducts;
        private System.Windows.Forms.Label lbl_menu;
        private System.Windows.Forms.Button btn_SeeProducts;
        private System.Windows.Forms.Button btn_exit;
    }
}

