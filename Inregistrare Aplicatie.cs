using FontAwesome.Sharp;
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
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MonuCare_Aplicatia
{
    public partial class InregistrareAplicatie : Form
    {
        private string connectionString = "Server=DESKTOP-197AHFD;Database=BazaDeDate_MonuCare;Trusted_Connection=True;";

        private System.Drawing.Point ultimaPozitieCursor;

        public InregistrareAplicatie()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InregistrareAplicatie_Load(object sender, EventArgs e)
        {
            txtParolaUtilizator.PasswordChar = '*';

            tipuriDeUtilizatori();
            modificareButoane();

            LinearGradientBrush gradientBrush = new LinearGradientBrush(this.ClientRectangle, Color.White, Color.FromArgb(56, 67, 54), LinearGradientMode.Vertical);
            this.Paint += (s, args) =>
            {
                args.Graphics.FillRectangle(gradientBrush, this.ClientRectangle);
            };
        }

        private void tipuriDeUtilizatori()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT IdTipUtilizator, DenumireTipUtilizator FROM TipUtilizator";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TipUtilizator tip = new TipUtilizator(
                            Convert.ToInt32(reader["IdTipUtilizator"]),
                            reader["DenumireTipUtilizator"].ToString()
                        );
                        comboBoxTipUtilizator.Items.Add(tip);
                    }
                }
            }

            comboBoxTipUtilizator.DisplayMember = "DenumireTipUtilizator";
            comboBoxTipUtilizator.ValueMember = "IdTipUtilizator";
            if (comboBoxTipUtilizator.Items.Count > 0)
                comboBoxTipUtilizator.SelectedIndex = 0;
        }

        private void btnInregistrare_Click(object sender, EventArgs e)
        {
            string numeUtilizator = txtNumeUtilizator.Text;
            string email = txtEmailUtilizator.Text;
            string parola = txtParolaUtilizator.Text;
            string numarTelefon = txtNumarTelefon.Text;

            if (string.IsNullOrWhiteSpace(numeUtilizator) || string.IsNullOrWhiteSpace(parola) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(numarTelefon))
            {
                System.Windows.Forms.MessageBox.Show("Trebuie să completați toate câmpurile înainte de a continua!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string input = txtEmailUtilizator.Text.Trim();
            bool esteEmail = input.Contains("@");

            if (esteEmail && !Regex.IsMatch(input, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                System.Windows.Forms.MessageBox.Show("Adresa de email nu este validă!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(txtNumarTelefon.Text.Trim(), @"^07\d{8}$"))
            {
                System.Windows.Forms.MessageBox.Show("Numărul de telefon trebuie să înceapă cu 07 și să aibă exact 10 cifre!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(parola, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"))
            {
                System.Windows.Forms.MessageBox.Show("Parola trebuie să aibă cel puțin 8 caractere, o literă mare, o literă mică, o cifră și un caracter special!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxTipUtilizator.SelectedItem == null)
            {
                System.Windows.Forms.MessageBox.Show("Selectați un tip de utilizator!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TipUtilizator tipUtilizatorSelectat = (TipUtilizator)comboBoxTipUtilizator.SelectedItem;
            int idTipUtilizator = tipUtilizatorSelectat.IdTipUtilizator;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string interogareVerificareEmail = @"SELECT COUNT(*) 
                                                     FROM Utilizator 
                                                     WHERE EmailUtilizator = @EmailUtilizator";

                    using (SqlCommand checkCmd = new SqlCommand(interogareVerificareEmail, con))
                    {
                        checkCmd.Parameters.AddWithValue("@EmailUtilizator", email);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            System.Windows.Forms.MessageBox.Show("Există deja un cont cu acest email!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string interogareVerificareNumeUtilizator = @"SELECT COUNT(*) 
                                                                  FROM Utilizator 
                                                                  WHERE NumeUtilizator = @NumeUtilizator";

                    using (SqlCommand checkCmd = new SqlCommand(interogareVerificareNumeUtilizator, con))
                    {
                        checkCmd.Parameters.AddWithValue("@NumeUtilizator", numeUtilizator);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            System.Windows.Forms.MessageBox.Show("Există deja un cont cu acest nume de utilizator!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string interogareInserare = @"INSERT INTO Utilizator (NumeUtilizator, EmailUtilizator, ParolaUtilizator, NumarTelefon, TipUtilizator)
                                                  OUTPUT INSERTED.IdUtilizator
                                                  VALUES (@NumeUtilizator, @EmailUtilizator, @ParolaUtilizator, @NumarTelefon, @TipUtilizator)";

                    using (SqlCommand cmd = new SqlCommand(interogareInserare, con))
                    {
                        cmd.Parameters.AddWithValue("@NumeUtilizator", numeUtilizator);
                        cmd.Parameters.AddWithValue("@EmailUtilizator", email);
                        cmd.Parameters.AddWithValue("@ParolaUtilizator", parola);
                        cmd.Parameters.AddWithValue("@NumarTelefon", numarTelefon);
                        cmd.Parameters.AddWithValue("@TipUtilizator", idTipUtilizator);

                        int idUtilizator = (int)cmd.ExecuteScalar();
                        System.Windows.Forms.MessageBox.Show("Contul a fost creat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        UtilizatorLogat.UtilizatorCurent = new Utilizator(
                             idUtilizator,
                             numeUtilizator,
                             email,
                             parola,
                             numarTelefon,
                             tipUtilizatorSelectat
                         );

                        Pagina_principala acasa_forms = new Pagina_principala();
                        acasa_forms.Show();
                        this.Hide();
                    }
                }

                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Eroare la înregistrare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void afiseazaParolaCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAfiseazaParola.Checked)
            {
                txtParolaUtilizator.PasswordChar = '\0';
            } 
            else
            {
                txtParolaUtilizator.PasswordChar = '*';
            }
        }

        private void numeUtilizatorTxtBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !"ăîâșțĂÎÂȘȚ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNumarTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void modificareButoane()
        {
            btnInregistrare.FlatStyle = FlatStyle.Flat;
            btnInregistrare.FlatAppearance.BorderSize = 0;

            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;
        }

        private void AutentificareLabel_Click(object sender, EventArgs e)
        {
            Logare logare_forms = new Logare();
            logare_forms.Show();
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

        private void InregistrareAplicatie_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new System.Drawing.Point(e.X, e.Y);
        }

        private void InregistrareAplicatie_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }
    }
}
