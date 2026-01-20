using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using FontAwesome.Sharp;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace MonuCare_Aplicatia
{
    public partial class Vizualizare_Cont : Form
    {
        private Label labelNumeUtilizator;
        private Label labelEmailUtilizator;
        private Label labelParolaUtilizator;
        private Label labelNumarTelefon;
        private Label labelTipUtilizator;

        private Label lblNumeUtilizator;
        private Label lblEmailUtilizator;
        private Label lblParolaUtilizator;
        private Label lblNumarTelefon;
        private Label lblTipUtilizator;

        private TextBox txtNumeUtilizator;
        private TextBox txtEmailUtilizator;
        private TextBox txtParolaUtilizator;
        private TextBox txtNumarTelefon;
        private TextBox txtTipUtilizator;

        private Button btnEditare;
        private Button btnSalveaza;
        private Button btnAnuleaza;

        private Utilizator utilizatorCurent;

        private Point ultimaPozitieCursor;

        public Vizualizare_Cont()
        {
            InitializeComponent();

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Vizualizare_Cont_Load(object sender, EventArgs e)
        {
            MonumentBD monumentBD = new MonumentBD();
            utilizatorCurent = monumentBD.GetUtilizator(UtilizatorLogat.UtilizatorCurent.IdUtilizator);

            conditieButoaneUtilizator();
            afisareDateProfil();
            modificareButoaneBara();  
        }

        private void conditieButoaneUtilizator()
        {
            if (UtilizatorLogat.UtilizatorCurent.TipUtilizator.IdTipUtilizator == 1 || UtilizatorLogat.UtilizatorCurent.TipUtilizator.IdTipUtilizator == 2)
            {
                btnMesaje.Visible = true;
            }
            else
            {
                btnMesaje.Visible = false;
            }

            if (UtilizatorLogat.UtilizatorCurent.TipUtilizator.IdTipUtilizator == 1)
            {
                btnMonumente.Visible = true;
            }
            else
            {
                btnMonumente.Visible = false;
            }
        }

        private void afisareDateProfil()
        {
            flowLayoutPanelDateCont.Controls.Clear();
            panelDateCont.Controls.Clear();
            flowLayoutPanelDateCont.Controls.Add(panelTitluDate);

            pictureBoxCont.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Poze", "pozaProfil.png"));
            pictureBoxCont.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCont.BackColor = Color.Transparent;

            FlowLayoutPanel panelInterior = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Dock = DockStyle.Fill,
                Width = panelDateCont.Width - 70,
                AutoScroll = true,
                WrapContents = false,
                Padding = new Padding(5)
            };

            lblNumeUtilizator = new Label
            {
                Text = "Nume de utilizator:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true
            };
            labelNumeUtilizator = new Label
            {
                Text = utilizatorCurent.NumeUtilizator,
                Font = new Font("Segoe UI", 14),
                AutoSize = true
            };

            lblEmailUtilizator = new Label
            {
                Text = "Adresa de e-mail:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true
            };
            labelEmailUtilizator = new Label
            {
                Text = utilizatorCurent.EmailUtilizator,
                Font = new Font("Segoe UI", 14),
                AutoSize = true
            };

            lblParolaUtilizator = new Label
            {
                Text = "Parola:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true
            };
            labelParolaUtilizator = new Label
            {
                Text = utilizatorCurent.ParolaUtilizator,
                Font = new Font("Segoe UI", 14),
                AutoSize = true
            };

            lblNumarTelefon = new Label
            {
                Text = "Numărul de telefon:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true
            };
            labelNumarTelefon = new Label
            {
                Text = utilizatorCurent.NumarTelefon,
                Font = new Font("Segoe UI", 14),
                AutoSize = true
            };

            lblTipUtilizator = new Label
            {
                Text = "Tipul de utilizator:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true
            };
            labelTipUtilizator = new Label
            {
                Text = utilizatorCurent.TipUtilizator.DenumireTipUtilizator,
                Font = new Font("Segoe UI", 14),
                AutoSize = true
            };

            panelInterior.Controls.Add(lblNumeUtilizator);
            panelInterior.Controls.Add(creeazaRandDate(labelNumeUtilizator));

            panelInterior.Controls.Add(lblEmailUtilizator);
            panelInterior.Controls.Add(creeazaRandDate(labelEmailUtilizator));

            panelInterior.Controls.Add(lblParolaUtilizator);
            panelInterior.Controls.Add(creeazaRandDate(labelParolaUtilizator));

            panelInterior.Controls.Add(lblNumarTelefon);
            panelInterior.Controls.Add(creeazaRandDate(labelNumarTelefon));

            panelInterior.Controls.Add(lblTipUtilizator);
            panelInterior.Controls.Add(creeazaRandDate(labelTipUtilizator));

            btnEditare = new Button
            {
                Text = "✏️ Editează datele contului",
                BackColor = Color.White,
                ForeColor = Color.Black,
                Width = 600,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                Visible = true,
                Margin = new Padding(10)
            };
            btnEditare.Click += btnEditare_Click;

            FlowLayoutPanel panelButoane = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(10),
                Padding = new Padding(0),
            };

            btnSalveaza = new Button
            {
                Text = "💾 Salvează",
                BackColor = Color.White,
                ForeColor = Color.Black,
                Width = 150,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            btnSalveaza.Click += btnSalveaza_Click;

            btnAnuleaza = new Button
            {
                Text = "❌ Anulează",
                BackColor = Color.White,
                ForeColor = Color.Black,
                Width = 150,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            btnAnuleaza.Click += btnAnuleaza_Click;

            panelInterior.Controls.Add(btnEditare);
            panelButoane.Controls.Add(btnSalveaza);
            panelButoane.Controls.Add(btnAnuleaza);
            panelInterior.Controls.Add(panelButoane);

            panelDateCont.Controls.Clear();
            panelDateCont.Controls.Add(panelInterior);

            flowLayoutPanelDateCont.Controls.Add(panelDateCont);
        }

        private MarginiPanel creeazaRandDate(Control valoare)
        {
            panelDateCont.Refresh();

            var panelDate = new MarginiPanel
            {
                AutoSize = true,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(232, 221, 204),
                Padding = new Padding(10),
                MinimumSize = new Size(650, 40),
                MaximumSize = new Size(900, 100)
            };

            panelDate.Controls.Add(valoare);
            return panelDate;
        }

        private void btnEditare_Click(object sender, EventArgs e)
        {
            panelDateCont.Controls.Clear();

            FlowLayoutPanel panelEditare = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false
            };

            var lblNumeUtilizatorModif = new Label
            {
                Text = "Nume de utilizator:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 15)
            };
            txtNumeUtilizator = new TextBox
            {
                Text = utilizatorCurent.NumeUtilizator,
                Font = new Font("Segoe UI", 14),
                Size = new Size(600, 50),
                Margin = new Padding(0, 0, 0, 15),
                BackColor = Color.FromArgb(232, 221, 204),
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None
            };

            var lblEmailUtilizatorModif = new Label
            {
                Text = "Adresa de e-mail:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 15)
            };
            txtEmailUtilizator = new TextBox
            {
                Text = utilizatorCurent.EmailUtilizator,
                Font = new Font("Segoe UI", 14),
                Size = new Size(600, 50),
                Margin = new Padding(0, 0, 0, 15),
                BackColor = Color.FromArgb(232, 221, 204),
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None
            };

            var lblParolaModif = new Label
            {
                Text = "Parola:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 15)
            };
            txtParolaUtilizator = new TextBox
            {
                Text = utilizatorCurent.ParolaUtilizator,
                Font = new Font("Segoe UI", 14),
                Size = new Size(600, 50),
                Margin = new Padding(0, 0, 0, 15),
                BackColor = Color.FromArgb(232, 221, 204),
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None
            };

            var lblNumarTelefonModif = new Label
            {
                Text = "Număr de telefon:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 15)
            };
            txtNumarTelefon = new TextBox
            {
                Text = utilizatorCurent.NumarTelefon,
                Font = new Font("Segoe UI", 14),
                Size = new Size(600, 50),
                Margin = new Padding(0, 0, 0, 15),
                BackColor = Color.FromArgb(232, 221, 204),
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None
            };

            FlowLayoutPanel panelButoane = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(10),
                Padding = new Padding(0),
            };

            btnSalveaza.Visible = true;
            btnAnuleaza.Visible = true;
            btnEditare.Visible = false;

            panelEditare.Controls.Add(lblNumeUtilizatorModif);
            panelEditare.Controls.Add(creeazaRandEditare(txtNumeUtilizator));

            panelEditare.Controls.Add(lblEmailUtilizatorModif);
            panelEditare.Controls.Add(creeazaRandEditare(txtEmailUtilizator));

            panelEditare.Controls.Add(lblParolaModif);
            panelEditare.Controls.Add(creeazaRandEditare(txtParolaUtilizator));

            panelEditare.Controls.Add(lblNumarTelefonModif);
            panelEditare.Controls.Add(creeazaRandEditare(txtNumarTelefon));

            panelButoane.Controls.Add(btnSalveaza);
            panelButoane.Controls.Add(btnAnuleaza);
            panelEditare.Controls.Add(panelButoane);

            panelDateCont.Controls.Add(panelEditare);
        }

        private MarginiPanel creeazaRandEditare(Control ctrl)
        {
            var panelEditare = new MarginiPanel
            {
                AutoSize = true,
                Margin = new Padding(10, 0, 10, 15),
                BackColor = Color.FromArgb(232, 221, 204),
                Padding = new Padding(10),
                MinimumSize = new Size(650, 50),
                MaximumSize = new Size(900, 100)
            };

            ctrl.Dock = DockStyle.Fill;

            panelEditare.Controls.Add(ctrl);
            return panelEditare;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            string numeNou = txtNumeUtilizator.Text.Trim();
            string emailNou = txtEmailUtilizator.Text.Trim();
            string parolaNoua = txtParolaUtilizator.Text.Trim();
            string telefonNou = txtNumarTelefon.Text.Trim();

            if (string.IsNullOrWhiteSpace(numeNou) || string.IsNullOrWhiteSpace(parolaNoua) || string.IsNullOrWhiteSpace(emailNou) || string.IsNullOrWhiteSpace(telefonNou))
            {
                MessageBox.Show("Trebuie să completați toate câmpurile!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!emailNou.Contains("@") || !Regex.IsMatch(emailNou, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                MessageBox.Show("Adresa de email nu este validă!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(telefonNou, @"^07\d{8}$"))
            {
                MessageBox.Show("Numărul de telefon trebuie să înceapă cu 07 și să aibă exact 10 cifre!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(parolaNoua, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"))
            {
                MessageBox.Show("Parola trebuie să aibă cel puțin 8 caractere, o literă mare, o literă mică, o cifră și un caracter special!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MonumentBD utilizatorBD = new MonumentBD();
            utilizatorBD.ActualizeazaDateUtilizator(new Utilizator
            {
                IdUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator,
                NumeUtilizator = numeNou,
                EmailUtilizator = emailNou,
                ParolaUtilizator = parolaNoua,
                NumarTelefon = telefonNou,
                TipUtilizator = UtilizatorLogat.UtilizatorCurent.TipUtilizator
            });

            UtilizatorLogat.UtilizatorCurent.NumeUtilizator = numeNou;
            UtilizatorLogat.UtilizatorCurent.EmailUtilizator = emailNou;
            UtilizatorLogat.UtilizatorCurent.ParolaUtilizator = parolaNoua;
            UtilizatorLogat.UtilizatorCurent.NumarTelefon = telefonNou;

            UtilizatorLogat.UtilizatorCurent = utilizatorBD.GetUtilizator(UtilizatorLogat.UtilizatorCurent.IdUtilizator);
            utilizatorCurent = UtilizatorLogat.UtilizatorCurent;

            panelDateCont.Controls.Clear();
            flowLayoutPanelDateCont.Controls.Clear();
            afisareDateProfil();

            MessageBox.Show("Datele au fost actualizate!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            DialogResult rezultat = MessageBox.Show("Ești sigur că vrei să renunți la modificările făcute?", "Confirmare anulare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes)
            {
                panelDateCont.Controls.Clear();
                flowLayoutPanelDateCont.Controls.Clear();
                afisareDateProfil();
            }
        }

        private void panelFundal_Paint(object sender, PaintEventArgs e)
        {
            Color culoareVerde = Color.FromArgb(56, 67, 54);
            Color culoareCrem = Color.FromArgb(219, 207, 197);

            LinearGradientBrush gradientBrush = new LinearGradientBrush(panelFereastra.ClientRectangle, culoareCrem, culoareVerde, LinearGradientMode.Vertical); 
            e.Graphics.FillRectangle(gradientBrush, panelFundal.ClientRectangle);
        }

        private void modificareButoaneBara()
        {
            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;

            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;
        }

        private void btnHarta_Click(object sender, EventArgs e)
        {
            Harta harta_forms = new Harta();
            harta_forms.Show();
            this.Hide();
        }

        private void btnAcasa_Click(object sender, EventArgs e)
        {
            Pagina_principala acasa_forms = new Pagina_principala();
            acasa_forms.Show();
            this.Hide();
        }

        private void btnCont_Click(object sender, EventArgs e)
        {
            Vizualizare_Cont profil_forms = new Vizualizare_Cont();
            profil_forms.Show();
            this.Hide();
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Favorite favorite_forms = new Favorite(idUtilizator);
            favorite_forms.Show();
            this.Hide();
        }

        private void btnRecenzii_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Recenzii recenzii_forms = new Recenzii(idUtilizator);
            recenzii_forms.Show();
            this.Hide();
        }

        private void btnMesaje_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Mesaje mesaje_forms = new Mesaje(idUtilizator);
            mesaje_forms.Show();
            this.Hide();
        }

        private void btnIstoric_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Istoricul_navigarilor istoric_forms = new Istoricul_navigarilor(idUtilizator);
            istoric_forms.Show();
            this.Hide();
        }

        private void btnMonumente_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Monumente proprietati_forms = new Monumente(idUtilizator);
            proprietati_forms.Show();
            this.Hide();
        }

        private void btnContact_Click(object sender, EventArgs e)
        {
            Contact contact_forms = new Contact();
            contact_forms.Show();
        }

        private void btnDeconectare_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Ești sigur că vrei să te deconectezi?", "Confirmare deconectare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Logare logare_forms = new Logare();
                logare_forms.Show();
                this.Hide();
            }
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelFundal_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }

        private void panelFundal_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }
    }
}
