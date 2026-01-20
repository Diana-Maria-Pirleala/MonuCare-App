using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonuCare_Aplicatia
{
    public partial class Monumente : Form
    {
        private List<Monument> monumentePostate;

        private int IdUtilizator;

        private Point ultimaPozitieCursor;

        public Monumente(int idUtilizator)
        {
            InitializeComponent();

            IdUtilizator = idUtilizator;

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Proprietati_Load(object sender, EventArgs e)
        {
           MonumentBD monumentBD = new MonumentBD();
           monumentePostate = monumentBD.GetMonumentePostate(IdUtilizator);

           listaMonumentePostate();
           conditieTipUtilizator();
           modificareButoane();
        }

        private void conditieTipUtilizator()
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

        private void listaMonumentePostate()
        {
            flowLayoutPanelMonumentePostate.Controls.Clear();
            flowLayoutPanelMonumentePostate.AutoScroll = true;

            foreach (Monument monument in monumentePostate)
            {
                flowLayoutPanelMonumentePostate.Controls.Add(monumentPanel(monument));
            }

            if (monumentePostate.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument postat.",
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelMonumentePostate.ClientSize
                };

                flowLayoutPanelMonumentePostate.Controls.Add(labelListaGoala);
                return;
            }
        }

        private Panel monumentPanel(Monument monument)
        {
            MarginiPanel panelMonument = new MarginiPanel
            {
                Width = 1580,
                Height = 150,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Margin = new Padding(10)
            };

            Color culoareInitiala = panelMonument.BackColor;
            Color culoareMouse = Color.FromArgb(230, 255, 230);

            panelMonument.MouseEnter += (s, e) => panelMonument.BackColor = culoareMouse;
            panelMonument.MouseLeave += (s, e) => panelMonument.BackColor = culoareInitiala;

            foreach (Control ctrl in panelMonument.Controls)
            {
                ctrl.MouseEnter += (s, e) => panelMonument.BackColor = culoareMouse;
                ctrl.MouseLeave += (s, e) => panelMonument.BackColor = culoareInitiala;
            }

            string calePoze = Path.Combine(Application.StartupPath, "Poze");
            string pozaDefault = Path.Combine(calePoze, "default_image.png");

            string denumireFisier = (monument.Imagini != null && monument.Imagini.Count > 0)
                        ? monument.Imagini[0].DenumireFisier
                        : null;

            string caleImagine = !string.IsNullOrEmpty(denumireFisier)
                ? Path.Combine(calePoze, denumireFisier)
                : pozaDefault;

            if (!File.Exists(caleImagine))
                caleImagine = pozaDefault;

            PictureBox pictureBox = new PictureBox
            {
                Image = Image.FromFile(caleImagine),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 120,
                Height = 120,
                Location = new Point(10, 10)
            };

            Label labelDenumireMonument = new Label
            {
                Text = monument.DenumireMonument,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(140, 10),
                Width = 300
            };

            Label labelLocalizareMonument = new Label
            {
                Text = $"{monument.Strada.DenumireStrada}, {(monument.NumarStrada == 0 ? "-" : monument.NumarStrada.ToString())}, {monument.Localitate.DenumireLocalitate}, {monument.Regiune.DenumireRegiune}",
                Location = new Point(140, 55),
                Width = 700
            };

            Label labelDataPostare = new Label
            {
                Text = monument.DataPostare.HasValue ? monument.DataPostare.Value.ToString("dd MMM yyyy") : "Data necunoscută",
                Location = new Point(1490, 120),
                AutoSize = true,
                ForeColor = Color.DarkSlateGray,
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };

            Button btnVeziDetaliiMonument = new Button
            {
                Text = "🏰 Vezi detalii monument",
                Location = new Point(140, 90),
                Width = 210,
                Height = 35,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnVeziDetaliiMonument.FlatAppearance.BorderSize = 0;
            btnVeziDetaliiMonument.Click += (s, e) => {
                VizualizeazaDetaliiMonument(monument);
            };

            Button btnStergeMonument = new Button
            {
                Text = "🗑 Șterge",
                Location = new Point(380, 90),
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(255, 112, 67),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnStergeMonument.FlatAppearance.BorderSize = 0;
            btnStergeMonument.Click += (s, e) =>
            {
                var confirmareStergere = MessageBox.Show("Ești sigur că vrei să ștergi acest monument?", "Confirmare ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmareStergere == DialogResult.Yes)
                {
                    StergePostare(monument);
                    flowLayoutPanelMonumentePostate.Controls.Remove(panelMonument);
                }
            };

            Button btnEditeazaMonument = new Button
            {
                Text = "✏️ Editează monumentul",
                Location = new Point(510, 90),
                Width = 200,
                Height = 35,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEditeazaMonument.FlatAppearance.BorderSize = 0;
            btnEditeazaMonument.Click += (s, e) =>
            {
                Editare_Monument editareMonument_forms = new Editare_Monument(monument);
                editareMonument_forms.Show();
                this.Hide();
            };

            Label pictogramaMonument = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 20),
                Location = new Point(panelMonument.Width - 140, 5),
                BackColor = Color.Transparent
            };

            string denumireTipMonument = monument.TipMonument.DenumireTipMonument.ToLower();
            if (denumireTipMonument == "castel" || denumireTipMonument == "palat")
            {
                pictogramaMonument.Text = "🏰";
            }
            else if (denumireTipMonument == "muzeu")
            {
                pictogramaMonument.Text = "🏛️";
            }
            else if (denumireTipMonument == "conac")
            {
                pictogramaMonument.Text = "🏠";
            }
            else if (denumireTipMonument == "amfiteatru")
            {
                pictogramaMonument.Text = "🏛️";
            }
            else if (denumireTipMonument == "cetate")
            {
                pictogramaMonument.Text = "🏯";
            }
            else if (denumireTipMonument == "biserică" || denumireTipMonument == "mănăstire")
            {
                pictogramaMonument.Text = "⛪";
            }
            else if (denumireTipMonument == "moschee")
            {
                pictogramaMonument.Text = "🕌";
            }
            else if (denumireTipMonument == "sinagoga")
            {
                pictogramaMonument.Text = "🕍";
            }
            else if (denumireTipMonument == "statuie" || denumireTipMonument == "sculptură")
            {
                pictogramaMonument.Text = "🗿";
            }
            else if (denumireTipMonument == "fabrică")
            {
                pictogramaMonument.Text = "🏭";
            }
            else if (denumireTipMonument == "zid" || denumireTipMonument == "fortareață")
            {
                pictogramaMonument.Text = "🧱";
            }
            else
            {
                pictogramaMonument.Text = "📍";
            }

            panelMonument.Controls.Add(pictureBox);
            panelMonument.Controls.Add(labelDenumireMonument);
            panelMonument.Controls.Add(labelLocalizareMonument);
            panelMonument.Controls.Add(labelDataPostare);
            panelMonument.Controls.Add(btnVeziDetaliiMonument);
            panelMonument.Controls.Add(btnStergeMonument);
            panelMonument.Controls.Add(btnEditeazaMonument);
            panelMonument.Controls.Add(pictogramaMonument);
            flowLayoutPanelMonumentePostate.Controls.Add(panelMonument);

            return panelMonument;
        }

        private void txtNumeMonument_TextChanged(object sender, EventArgs e)
        {
            string cautareNume = txtNumeMonument.Text.ToLower();

            flowLayoutPanelMonumentePostate.Controls.Clear();

            foreach (var monument in monumentePostate)
            {
                bool potrivireNume = string.IsNullOrWhiteSpace(cautareNume) ||
                                    monument.DenumireMonument.ToLower().Contains(cautareNume);

                if (potrivireNume)
                {
                    flowLayoutPanelMonumentePostate.Controls.Add(monumentPanel(monument));
                }
            }

            if (flowLayoutPanelMonumentePostate.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de monumente postate care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelMonumentePostate.ClientSize
                };

                flowLayoutPanelMonumentePostate.Controls.Add(labelListaGoala);
            }
        }

        private void txtNumeMonument_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLocatieMonument_TextChanged(object sender, EventArgs e)
        {
            string cautareLocatie = txtLocatieMonument.Text.ToLower();

            flowLayoutPanelMonumentePostate.Controls.Clear();

            foreach (var monument in monumentePostate)
            {

                string strada = monument.Strada.DenumireStrada ?? "";
                string localitate = monument.Localitate.DenumireLocalitate ?? "";
                string regiune = monument.Regiune.DenumireRegiune ?? "";

                bool potrivireLocatie = string.IsNullOrWhiteSpace(cautareLocatie) ||
                                       strada.ToLower().Contains(cautareLocatie) ||
                                       localitate.ToLower().Contains(cautareLocatie) ||
                                       regiune.ToLower().Contains(cautareLocatie);

                if (potrivireLocatie)
                {
                    flowLayoutPanelMonumentePostate.Controls.Add(monumentPanel(monument));
                }
            }

            if (flowLayoutPanelMonumentePostate.Controls.Count == 0)
            {
                Label labelNuMonumenteIstoric = new Label
                {
                    Text = "Nu ai niciun monument în lista de monumente postate care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelMonumentePostate.ClientSize
                };

                flowLayoutPanelMonumentePostate.Controls.Add(labelNuMonumenteIstoric);
            }
        }

        private void txtLocatieMonument_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void StergePostare(Monument monument)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumentBD.StergePostareMonument(monument.IdMonument, IdUtilizator);

            monumentePostate.Remove(monument);
            listaMonumentePostate();

            MessageBox.Show("Monumentul a fost șters din lista de postări!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void modificareButoane()
        {
            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

            btnPosteazaMonument.FlatStyle = FlatStyle.Flat;
            btnPosteazaMonument.BackColor = Color.Transparent;
            btnPosteazaMonument.FlatAppearance.BorderSize = 0;

            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;
        }

        private void VizualizeazaDetaliiMonument(Monument monument)
        {
            VizualizareMonument vizualizare_form = new VizualizareMonument(monument);
            vizualizare_form.Show();
            this.Hide();
        }

        private void btnPosteazaMonument_Click(object sender, EventArgs e)
        {
            Posteaza_Monument postare_form = new Posteaza_Monument();
            postare_form.Show();
            this.Hide();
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
            Vizualizare_Cont vizualizare_Cont_forms = new Vizualizare_Cont();
            vizualizare_Cont_forms.Show();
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

        private void btnMesaje_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Mesaje mesaje_forms = new Mesaje(idUtilizator);
            mesaje_forms.Show();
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

        private void Monumente_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }

        private void Monumente_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }
    }
}
