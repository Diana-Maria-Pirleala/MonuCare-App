namespace MonuCare_Aplicatia
{
    partial class Contact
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
            this.btnMinimizare = new FontAwesome.Sharp.IconButton();
            this.btnInchidere = new FontAwesome.Sharp.IconButton();
            this.panelFundal = new System.Windows.Forms.Panel();
            this.panelContact = new System.Windows.Forms.Panel();
            this.labelTelefon = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.panelFundal.SuspendLayout();
            this.panelContact.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMinimizare
            // 
            this.btnMinimizare.Font = new System.Drawing.Font("Segoe UI Black", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimizare.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnMinimizare.IconColor = System.Drawing.Color.Black;
            this.btnMinimizare.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMinimizare.Location = new System.Drawing.Point(517, 12);
            this.btnMinimizare.Name = "btnMinimizare";
            this.btnMinimizare.Size = new System.Drawing.Size(37, 50);
            this.btnMinimizare.TabIndex = 67;
            this.btnMinimizare.Text = "_";
            this.btnMinimizare.UseVisualStyleBackColor = true;
            this.btnMinimizare.Click += new System.EventHandler(this.btnMinimizare_Click);
            // 
            // btnInchidere
            // 
            this.btnInchidere.BackColor = System.Drawing.Color.Transparent;
            this.btnInchidere.IconChar = FontAwesome.Sharp.IconChar.X;
            this.btnInchidere.IconColor = System.Drawing.Color.Black;
            this.btnInchidere.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnInchidere.IconSize = 30;
            this.btnInchidere.Location = new System.Drawing.Point(560, 12);
            this.btnInchidere.Name = "btnInchidere";
            this.btnInchidere.Size = new System.Drawing.Size(33, 65);
            this.btnInchidere.TabIndex = 66;
            this.btnInchidere.UseVisualStyleBackColor = false;
            this.btnInchidere.Click += new System.EventHandler(this.btnInchidere_Click);
            // 
            // panelFundal
            // 
            this.panelFundal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(221)))), ((int)(((byte)(204)))));
            this.panelFundal.Controls.Add(this.panelContact);
            this.panelFundal.Controls.Add(this.btnMinimizare);
            this.panelFundal.Controls.Add(this.btnInchidere);
            this.panelFundal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFundal.Location = new System.Drawing.Point(0, 0);
            this.panelFundal.Name = "panelFundal";
            this.panelFundal.Size = new System.Drawing.Size(605, 325);
            this.panelFundal.TabIndex = 68;
            this.panelFundal.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFundal_Paint);
            // 
            // panelContact
            // 
            this.panelContact.BackColor = System.Drawing.Color.Transparent;
            this.panelContact.Controls.Add(this.labelTelefon);
            this.panelContact.Controls.Add(this.labelEmail);
            this.panelContact.Location = new System.Drawing.Point(58, 68);
            this.panelContact.Name = "panelContact";
            this.panelContact.Size = new System.Drawing.Size(496, 159);
            this.panelContact.TabIndex = 68;
            // 
            // labelTelefon
            // 
            this.labelTelefon.AutoSize = true;
            this.labelTelefon.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTelefon.Location = new System.Drawing.Point(3, 81);
            this.labelTelefon.Name = "labelTelefon";
            this.labelTelefon.Size = new System.Drawing.Size(264, 31);
            this.labelTelefon.TabIndex = 70;
            this.labelTelefon.Text = "Telefon: +40 922 222 888";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.Location = new System.Drawing.Point(3, 33);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(297, 31);
            this.labelEmail.TabIndex = 69;
            this.labelEmail.Text = "Email: suport@monucare.ro";
            // 
            // Contact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(207)))), ((int)(((byte)(197)))));
            this.ClientSize = new System.Drawing.Size(605, 325);
            this.Controls.Add(this.panelFundal);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Contact";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Contact";
            this.Load += new System.EventHandler(this.Contact_Load);
            this.panelFundal.ResumeLayout(false);
            this.panelContact.ResumeLayout(false);
            this.panelContact.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnMinimizare;
        private FontAwesome.Sharp.IconButton btnInchidere;
        private System.Windows.Forms.Panel panelFundal;
        private System.Windows.Forms.Panel panelContact;
        private System.Windows.Forms.Label labelTelefon;
        private System.Windows.Forms.Label labelEmail;
    }
}