using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace MonuCare_Aplicatia
{
    public partial class Logare : Form
    {
        private string connectionString = "Server=DESKTOP-197AHFD;Database=BazaDeDate_MonuCare;Trusted_Connection=True;";

        private Point ultimaPozitieCursor;

        public Logare()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.None;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Logare_Load(object sender, EventArgs e)
        {
            txtParola.PasswordChar = '*';

            modificareButoane();

            LinearGradientBrush gradientBrush = new LinearGradientBrush(
            this.ClientRectangle,
            Color.White,
            Color.FromArgb(56, 67, 54),
            LinearGradientMode.Vertical);

            this.Paint += (s, args) =>
            {
                args.Graphics.FillRectangle(gradientBrush, this.ClientRectangle);
            };
        }

        private void btnLogare_Click(object sender, EventArgs e)
        {
            string email_numeUtilizator = txtEmail.Text.Trim();  
            string parolaUtilizator = txtParola.Text;

            if (string.IsNullOrWhiteSpace(email_numeUtilizator) || string.IsNullOrWhiteSpace(parolaUtilizator))
            {
                MessageBox.Show("Trebuie să introduceți email-ul sau numele de utilizator și parola înainte de a vă loga!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool esteEmail = email_numeUtilizator.Contains("@");

            if (esteEmail && !Regex.IsMatch(email_numeUtilizator, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                MessageBox.Show("Adresa de email nu este validă!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string interogare = @"SELECT * 
                                    FROM Utilizator 
                                    WHERE (EmailUtilizator = @Email_NumeUtilizator OR NumeUtilizator = @Email_NumeUtilizator) 
                                    AND ParolaUtilizator = @ParolaUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogare, conn))
                {
                    cmd.Parameters.AddWithValue("@Email_NumeUtilizator", email_numeUtilizator);
                    cmd.Parameters.AddWithValue("@ParolaUtilizator", parolaUtilizator);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                TipUtilizator tipUtilizator = new TipUtilizator(
                                    Convert.ToInt32(reader["TipUtilizator"]),
                                    string.Empty
                                );

                                Utilizator utilizator = new Utilizator(
                                    Convert.ToInt32(reader["IdUtilizator"]),
                                    reader["NumeUtilizator"].ToString(),
                                    reader["EmailUtilizator"].ToString(),
                                    reader["ParolaUtilizator"].ToString(),
                                    reader["NumarTelefon"].ToString(),
                                    tipUtilizator
                                );

                                UtilizatorLogat.UtilizatorCurent = utilizator;

                                Pagina_principala acasa_forms = new Pagina_principala();
                                acasa_forms.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Email-ul/numele de utilizator sau parola sunt incorecte!", "Eroare logare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AfiseazaParolaCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAfiseazaParola.Checked)
            {
                txtParola.PasswordChar = '\0';
            }
            else
            {
                txtParola.PasswordChar = '*';
            }
        }

        private void modificareButoane()
        {
            btnLogare.FlatStyle = FlatStyle.Flat;
            btnLogare.FlatAppearance.BorderSize = 0;

            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;
        }
        private void InregistrareLabel_Click(object sender, EventArgs e)
        {
            InregistrareAplicatie inregistrare_forms = new InregistrareAplicatie();
            inregistrare_forms.Show();
            this.Hide();
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Logare_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }

        private void Logare_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point (e.X, e.Y);
        }
    }
}
