using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonuCare_Aplicatia
{
    public partial class Contact : Form
    {
        public Contact()
        {
            InitializeComponent();
        }

        private void Contact_Load(object sender, EventArgs e)
        {
            modificareButoaneBara();
        }

        private void panelFundal_Paint(object sender, PaintEventArgs e)
        {
            Color culoareVerde = Color.FromArgb(56, 67, 54); 
            Color culoareCrem = Color.FromArgb(232, 221, 204); 

            LinearGradientBrush gradientBrush = new LinearGradientBrush(panelFundal.ClientRectangle, culoareCrem, culoareVerde, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(gradientBrush, panelFundal.ClientRectangle);
        }

        private void modificareButoaneBara()
        {
            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;
        }

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

    }
}
