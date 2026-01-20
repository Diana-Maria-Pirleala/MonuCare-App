using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonuCare_Aplicatia
{
    public partial class Istoricul_navigarilor : Form
    {
        private List<IstoricNavigari> monumenteListaIstoric;

        private int IdUtilizator;

        private Point ultimaPozitieCursor;

        public Istoricul_navigarilor(int idUtilizator)
        {
            InitializeComponent();

            IdUtilizator = idUtilizator;

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Istoricul_navigarilor_Load(object sender, EventArgs e)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumenteListaIstoric = monumentBD.GetIstoricMonumente(IdUtilizator);

            listaIstoric();
            modificareButoane();
            conditieTipUtilizator();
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

        private void listaIstoric()
        {
            flowLayoutPanelIstoric.Controls.Clear();
            flowLayoutPanelIstoric.AutoScroll = true;

            foreach (IstoricNavigari istoric in monumenteListaIstoric)
            {
                flowLayoutPanelIstoric.Controls.Add(afiseazaMonument(istoric.Monument, istoric));
            }

            if (monumenteListaIstoric.Count == 0)
            {
                Label listaIstoricGoala = new Label
                {
                    Text = "Nu ai niciun monument încă în lista de istoric.",
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelIstoric.ClientSize
                };

                flowLayoutPanelIstoric.Controls.Add(listaIstoricGoala);
                return;
            }
        }

        private Panel afiseazaMonument(Monument monument, IstoricNavigari istoric)
        {
            MarginiPanel panelMonument = new MarginiPanel
            {
                Width = 1220,
                Height = 150,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 245, 220),
                Margin = new Padding(10),
                Cursor = Cursors.Hand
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

            Label labelDataAdaugare = new Label
            {
                Text = istoric.DataNavigare.ToString("dd MMM yyyy"),
                Location = new Point(1080, 120),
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
            btnStergeMonument.Click += (s, e) =>
            {
                var confirmareStergere = MessageBox.Show("Ești sigur că vrei să ștergi acest monument din lista de istoric?", "Confirmare ștergere monument", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmareStergere == DialogResult.Yes)
                {
                    stergeMonumentDinIstoric(istoric);
                    flowLayoutPanelIstoric.Controls.Remove(panelMonument);
                }
            };

            Label pictogramaMonument = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 20),
                Location = new Point(panelMonument.Width - 100, 5),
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
            panelMonument.Controls.Add(labelDataAdaugare);
            panelMonument.Controls.Add(btnVeziDetaliiMonument);
            panelMonument.Controls.Add(btnStergeMonument);
            panelMonument.Controls.Add(pictogramaMonument);
            flowLayoutPanelIstoric.Controls.Add(panelMonument);

            return panelMonument;
        }

        private void txtDenumireMonument_TextChanged(object sender, EventArgs e)
        {
            string cautareNume = txtDenumireMonument.Text.ToLower();

            flowLayoutPanelIstoric.Controls.Clear();

            foreach (var istoric in monumenteListaIstoric)
            {
                bool potrivireNume = string.IsNullOrWhiteSpace(cautareNume) ||
                                    istoric.Monument.DenumireMonument.ToLower().Contains(cautareNume);

                if (potrivireNume)
                {
                    flowLayoutPanelIstoric.Controls.Add(afiseazaMonument(istoric.Monument, istoric));
                }
            }

            if (flowLayoutPanelIstoric.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de istoric care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelIstoric.ClientSize
                };

                flowLayoutPanelIstoric.Controls.Add(labelListaGoala);

            }       
        }

        private void txtLocatieMonument_TextChanged(object sender, EventArgs e)
        {
            string cautareLocatie = txtLocatieMonument.Text.ToLower();

            flowLayoutPanelIstoric.Controls.Clear();

            foreach (var istoric in monumenteListaIstoric)
            {

                string strada = istoric.Monument.Strada.DenumireStrada ?? "";
                string localitate = istoric.Monument.Localitate.DenumireLocalitate ?? "";
                string regiune = istoric.Monument.Regiune.DenumireRegiune ?? "";

                bool potrivireLocatie = string.IsNullOrWhiteSpace(cautareLocatie) ||
                                       strada.ToLower().Contains(cautareLocatie) ||
                                       localitate.ToLower().Contains(cautareLocatie) ||
                                       regiune.ToLower().Contains(cautareLocatie);

                if (potrivireLocatie)
                {
                    flowLayoutPanelIstoric.Controls.Add(afiseazaMonument(istoric.Monument, istoric));
                }
            }

            if (flowLayoutPanelIstoric.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de istoric care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelIstoric.ClientSize
                };

                flowLayoutPanelIstoric.Controls.Add(labelListaGoala);
            }
        }

        private void txtDenumireMonument_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !"ăîâșțĂÎÂȘȚ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLocatieMonument_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !"ăîâșțĂÎÂȘȚ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void filtreazaCheckBox()
        {
            flowLayoutPanelIstoric.Controls.Clear();

            List<int> checkBoxSelectat = new List<int>();

            if (checkBoxCastel.Checked)
                checkBoxSelectat.Add(1);

            if (checkBoxPalat.Checked)
                checkBoxSelectat.Add(2);

            if (checkBoxConac.Checked)
                checkBoxSelectat.Add(3);

            if (checkBoxCetate.Checked)
                checkBoxSelectat.Add(4);

            if (checkBoxBiserica.Checked)
                checkBoxSelectat.Add(5);

            if (checkBoxManastire.Checked)
                checkBoxSelectat.Add(6);

            if (checkBoxAmfiteatru.Checked)
                checkBoxSelectat.Add(7);

            if (checkBoxFabrica.Checked)
                checkBoxSelectat.Add(9);

            if (checkBoxSelectat.Count == 0)
            {
                foreach (var istoric in monumenteListaIstoric)
                {
                    flowLayoutPanelIstoric.Controls.Add(afiseazaMonument(istoric.Monument, istoric));
                }
            }
            else
            {
                foreach (var istoric in monumenteListaIstoric)
                {
                    if (checkBoxSelectat.Contains(istoric.Monument.TipMonument.IdTipMonument))
                    {
                        flowLayoutPanelIstoric.Controls.Add(afiseazaMonument(istoric.Monument, istoric));
                    }
                }

                if (flowLayoutPanelIstoric.Controls.Count == 0)
                {
                    Label labelListaGoala = new Label
                    {
                        Text = "Nu ai niciun monument în lista de istoric care să îndeplinească criteriile!",
                        ForeColor = Color.Black,
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        AutoSize = false,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Size = flowLayoutPanelIstoric.ClientSize
                    };

                    flowLayoutPanelIstoric.Controls.Add(labelListaGoala);

                }
            }
        }

        private void checkBoxCastel_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxPalat_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxConac_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxAmfiteatru_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxCetate_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxBiserica_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxManastire_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void checkBoxFabrica_CheckedChanged(object sender, EventArgs e)
        {
            filtreazaCheckBox();
        }

        private void stergeMonumentDinIstoric(IstoricNavigari istoric)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumentBD.StergeDinIstoric(istoric.Monument.IdMonument, IdUtilizator);

            monumenteListaIstoric.Remove(istoric);
            listaIstoric();
        }

        private void modificareButoane()
        {
            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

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
            Vizualizare_Cont cont_forms = new Vizualizare_Cont();
            cont_forms.Show();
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

        private void btnContact_Click(object sender, EventArgs e)
        { 
            Contact contact_forms = new Contact();
            contact_forms.Show();
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelFereastra_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }

        private void panelFereastra_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }
    }
}
