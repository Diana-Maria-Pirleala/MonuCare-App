namespace MonuCare_Aplicatia
{
    partial class Logare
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
            this.labelNumeAplicatie = new System.Windows.Forms.Label();
            this.btnMinimizare = new FontAwesome.Sharp.IconButton();
            this.btnInchidere = new FontAwesome.Sharp.IconButton();
            this.marginiPanelLogare = new MonuCare_Aplicatia.MarginiPanel();
            this.marginiPanelButon = new MonuCare_Aplicatia.MarginiPanel();
            this.btnLogare = new System.Windows.Forms.Button();
            this.marginiPanelParola = new MonuCare_Aplicatia.MarginiPanel();
            this.txtParola = new System.Windows.Forms.TextBox();
            this.marginiPanelEmail = new MonuCare_Aplicatia.MarginiPanel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.labelInregistrare = new System.Windows.Forms.Label();
            this.labelIntrebare = new System.Windows.Forms.Label();
            this.checkBoxAfiseazaParola = new System.Windows.Forms.CheckBox();
            this.labelParola = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelBineAtiRevenit = new System.Windows.Forms.Label();
            this.marginiPanelLogare.SuspendLayout();
            this.marginiPanelButon.SuspendLayout();
            this.marginiPanelParola.SuspendLayout();
            this.marginiPanelEmail.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelNumeAplicatie
            // 
            this.labelNumeAplicatie.AutoSize = true;
            this.labelNumeAplicatie.BackColor = System.Drawing.Color.Transparent;
            this.labelNumeAplicatie.Font = new System.Drawing.Font("Segoe UI", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNumeAplicatie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.labelNumeAplicatie.Location = new System.Drawing.Point(1437, 68);
            this.labelNumeAplicatie.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNumeAplicatie.Name = "labelNumeAplicatie";
            this.labelNumeAplicatie.Size = new System.Drawing.Size(323, 81);
            this.labelNumeAplicatie.TabIndex = 3;
            this.labelNumeAplicatie.Text = "MonuCare";
            // 
            // btnMinimizare
            // 
            this.btnMinimizare.Font = new System.Drawing.Font("Segoe UI Black", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimizare.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnMinimizare.IconColor = System.Drawing.Color.Black;
            this.btnMinimizare.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMinimizare.Location = new System.Drawing.Point(1693, 15);
            this.btnMinimizare.Margin = new System.Windows.Forms.Padding(4);
            this.btnMinimizare.Name = "btnMinimizare";
            this.btnMinimizare.Size = new System.Drawing.Size(36, 49);
            this.btnMinimizare.TabIndex = 65;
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
            this.btnInchidere.Location = new System.Drawing.Point(1737, 15);
            this.btnInchidere.Margin = new System.Windows.Forms.Padding(4);
            this.btnInchidere.Name = "btnInchidere";
            this.btnInchidere.Size = new System.Drawing.Size(44, 62);
            this.btnInchidere.TabIndex = 64;
            this.btnInchidere.UseVisualStyleBackColor = false;
            this.btnInchidere.Click += new System.EventHandler(this.btnInchidere_Click);
            // 
            // marginiPanelLogare
            // 
            this.marginiPanelLogare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.marginiPanelLogare.Controls.Add(this.marginiPanelButon);
            this.marginiPanelLogare.Controls.Add(this.marginiPanelParola);
            this.marginiPanelLogare.Controls.Add(this.marginiPanelEmail);
            this.marginiPanelLogare.Controls.Add(this.labelInregistrare);
            this.marginiPanelLogare.Controls.Add(this.labelIntrebare);
            this.marginiPanelLogare.Controls.Add(this.checkBoxAfiseazaParola);
            this.marginiPanelLogare.Controls.Add(this.labelParola);
            this.marginiPanelLogare.Controls.Add(this.labelEmail);
            this.marginiPanelLogare.Controls.Add(this.labelBineAtiRevenit);
            this.marginiPanelLogare.CornerRadius = 20;
            this.marginiPanelLogare.Location = new System.Drawing.Point(136, 91);
            this.marginiPanelLogare.Margin = new System.Windows.Forms.Padding(4);
            this.marginiPanelLogare.Name = "marginiPanelLogare";
            this.marginiPanelLogare.Size = new System.Drawing.Size(647, 716);
            this.marginiPanelLogare.TabIndex = 2;
            // 
            // marginiPanelButon
            // 
            this.marginiPanelButon.BackColor = System.Drawing.Color.White;
            this.marginiPanelButon.Controls.Add(this.btnLogare);
            this.marginiPanelButon.CornerRadius = 20;
            this.marginiPanelButon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.marginiPanelButon.Location = new System.Drawing.Point(189, 479);
            this.marginiPanelButon.Margin = new System.Windows.Forms.Padding(4);
            this.marginiPanelButon.Name = "marginiPanelButon";
            this.marginiPanelButon.Size = new System.Drawing.Size(209, 38);
            this.marginiPanelButon.TabIndex = 20;
            // 
            // btnLogare
            // 
            this.btnLogare.BackColor = System.Drawing.Color.White;
            this.btnLogare.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnLogare.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogare.Location = new System.Drawing.Point(25, 4);
            this.btnLogare.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogare.Name = "btnLogare";
            this.btnLogare.Size = new System.Drawing.Size(160, 31);
            this.btnLogare.TabIndex = 6;
            this.btnLogare.Text = "Logare";
            this.btnLogare.UseVisualStyleBackColor = false;
            this.btnLogare.Click += new System.EventHandler(this.btnLogare_Click);
            // 
            // marginiPanelParola
            // 
            this.marginiPanelParola.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.marginiPanelParola.Controls.Add(this.txtParola);
            this.marginiPanelParola.CornerRadius = 20;
            this.marginiPanelParola.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.marginiPanelParola.Location = new System.Drawing.Point(61, 353);
            this.marginiPanelParola.Margin = new System.Windows.Forms.Padding(4);
            this.marginiPanelParola.Name = "marginiPanelParola";
            this.marginiPanelParola.Size = new System.Drawing.Size(492, 38);
            this.marginiPanelParola.TabIndex = 18;
            // 
            // txtParola
            // 
            this.txtParola.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.txtParola.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParola.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParola.Location = new System.Drawing.Point(24, 4);
            this.txtParola.Margin = new System.Windows.Forms.Padding(4);
            this.txtParola.Name = "txtParola";
            this.txtParola.Size = new System.Drawing.Size(451, 32);
            this.txtParola.TabIndex = 0;
            // 
            // marginiPanelEmail
            // 
            this.marginiPanelEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.marginiPanelEmail.Controls.Add(this.txtEmail);
            this.marginiPanelEmail.CornerRadius = 20;
            this.marginiPanelEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.marginiPanelEmail.Location = new System.Drawing.Point(61, 238);
            this.marginiPanelEmail.Margin = new System.Windows.Forms.Padding(4);
            this.marginiPanelEmail.Name = "marginiPanelEmail";
            this.marginiPanelEmail.Size = new System.Drawing.Size(492, 38);
            this.marginiPanelEmail.TabIndex = 17;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(24, 4);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(451, 32);
            this.txtEmail.TabIndex = 0;
            // 
            // labelInregistrare
            // 
            this.labelInregistrare.AutoSize = true;
            this.labelInregistrare.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInregistrare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.labelInregistrare.Location = new System.Drawing.Point(437, 668);
            this.labelInregistrare.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelInregistrare.Name = "labelInregistrare";
            this.labelInregistrare.Size = new System.Drawing.Size(174, 23);
            this.labelInregistrare.TabIndex = 8;
            this.labelInregistrare.Text = "Înregistrează-te aici!";
            this.labelInregistrare.Click += new System.EventHandler(this.InregistrareLabel_Click);
            // 
            // labelIntrebare
            // 
            this.labelIntrebare.AutoSize = true;
            this.labelIntrebare.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntrebare.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.labelIntrebare.Location = new System.Drawing.Point(31, 668);
            this.labelIntrebare.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelIntrebare.Name = "labelIntrebare";
            this.labelIntrebare.Size = new System.Drawing.Size(164, 23);
            this.labelIntrebare.TabIndex = 7;
            this.labelIntrebare.Text = "Nu ai un cont încă? ";
            // 
            // checkBoxAfiseazaParola
            // 
            this.checkBoxAfiseazaParola.AutoSize = true;
            this.checkBoxAfiseazaParola.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxAfiseazaParola.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(137)))), ((int)(((byte)(112)))));
            this.checkBoxAfiseazaParola.Location = new System.Drawing.Point(441, 399);
            this.checkBoxAfiseazaParola.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxAfiseazaParola.Name = "checkBoxAfiseazaParola";
            this.checkBoxAfiseazaParola.Size = new System.Drawing.Size(148, 27);
            this.checkBoxAfiseazaParola.TabIndex = 6;
            this.checkBoxAfiseazaParola.Text = "Afișează parola";
            this.checkBoxAfiseazaParola.UseVisualStyleBackColor = true;
            this.checkBoxAfiseazaParola.CheckedChanged += new System.EventHandler(this.AfiseazaParolaCheckBox_CheckedChanged);
            // 
            // labelParola
            // 
            this.labelParola.AutoSize = true;
            this.labelParola.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelParola.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.labelParola.Location = new System.Drawing.Point(28, 319);
            this.labelParola.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelParola.Name = "labelParola";
            this.labelParola.Size = new System.Drawing.Size(88, 32);
            this.labelParola.TabIndex = 2;
            this.labelParola.Text = "Parola:";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.labelEmail.Location = new System.Drawing.Point(28, 203);
            this.labelEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(410, 32);
            this.labelEmail.TabIndex = 1;
            this.labelEmail.Text = "E-mail utilizator sau nume utilizator:";
            // 
            // labelBineAtiRevenit
            // 
            this.labelBineAtiRevenit.AutoSize = true;
            this.labelBineAtiRevenit.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBineAtiRevenit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(160)))), ((int)(((byte)(135)))));
            this.labelBineAtiRevenit.Location = new System.Drawing.Point(71, 62);
            this.labelBineAtiRevenit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelBineAtiRevenit.Name = "labelBineAtiRevenit";
            this.labelBineAtiRevenit.Size = new System.Drawing.Size(480, 81);
            this.labelBineAtiRevenit.TabIndex = 0;
            this.labelBineAtiRevenit.Text = "Bine ați revenit!";
            // 
            // Logare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1797, 910);
            this.Controls.Add(this.btnMinimizare);
            this.Controls.Add(this.btnInchidere);
            this.Controls.Add(this.labelNumeAplicatie);
            this.Controls.Add(this.marginiPanelLogare);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Logare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Logare";
            this.Load += new System.EventHandler(this.Logare_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Logare_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Logare_MouseMove);
            this.marginiPanelLogare.ResumeLayout(false);
            this.marginiPanelLogare.PerformLayout();
            this.marginiPanelButon.ResumeLayout(false);
            this.marginiPanelParola.ResumeLayout(false);
            this.marginiPanelParola.PerformLayout();
            this.marginiPanelEmail.ResumeLayout(false);
            this.marginiPanelEmail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MarginiPanel marginiPanelLogare;
        private System.Windows.Forms.Label labelInregistrare;
        private System.Windows.Forms.Label labelIntrebare;
        private System.Windows.Forms.CheckBox checkBoxAfiseazaParola;
        private System.Windows.Forms.Label labelParola;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelBineAtiRevenit;
        private MarginiPanel marginiPanelEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private MarginiPanel marginiPanelParola;
        private System.Windows.Forms.TextBox txtParola;
        private MarginiPanel marginiPanelButon;
        private System.Windows.Forms.Label labelNumeAplicatie;
        private FontAwesome.Sharp.IconButton btnMinimizare;
        private FontAwesome.Sharp.IconButton btnInchidere;
        private System.Windows.Forms.Button btnLogare;
    }
}