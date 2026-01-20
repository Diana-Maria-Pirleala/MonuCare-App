using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonuCare_Aplicatia
{
    public partial class Recenzii : Form
    {
        private List<Recenzie> listaRecenziiUtilizator;

        private int IdUtilizator;

        private int notaRecenzie = 0;

        private Point ultimaPozitieCursor;

        public Recenzii(int idUtilizator)
        {
            InitializeComponent();

            IdUtilizator = idUtilizator;

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Recenzii_Load(object sender, EventArgs e)
        {
            MonumentBD monumentBD = new MonumentBD();
            listaRecenziiUtilizator = monumentBD.GetRecenziiUtilizator(IdUtilizator);

            listaRecenzii();
            conditieTipUtilizator();
            modificareButoane();
            afisarePanelFiltrareNota();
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

        private void listaRecenzii()
        {
            flowLayoutPanelRecenzii.Controls.Clear();
            flowLayoutPanelRecenzii.AutoScroll = true;

            foreach (var recenzie in listaRecenziiUtilizator)
            {
                recenziePanel(recenzie.Monument, recenzie);
            }

            if (listaRecenziiUtilizator.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai lăsat nicio recenzie până acum!",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.Black,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = flowLayoutPanelRecenzii.ClientSize
                };
                flowLayoutPanelRecenzii.Controls.Add(labelListaGoala);
                return;
            }
        }

        private Panel recenziePanel(Monument monument, Recenzie recenzie)
        {
            MarginiPanel panelRecenzie = new MarginiPanel
            {
                BackColor = Color.FromArgb(219, 207, 197),
                Size = new Size(flowLayoutPanelRecenzii.Width - 60, 180),
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            Color culoareInitiala = panelRecenzie.BackColor;
            Color culoareMouse = Color.FromArgb(230, 255, 230);

            panelRecenzie.MouseEnter += (s, e) => panelRecenzie.BackColor = culoareMouse;
            panelRecenzie.MouseLeave += (s, e) => panelRecenzie.BackColor = culoareInitiala;

            foreach (Control ctrl in panelRecenzie.Controls)
            {
                ctrl.MouseEnter += (s, e) => panelRecenzie.BackColor = culoareMouse;
                ctrl.MouseLeave += (s, e) => panelRecenzie.BackColor = culoareInitiala;
            }

            Label labelDenumireMonument = new Label
            {
                Text = monument.DenumireMonument,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(10, 10)
            };

            Label labelNotaRecenzie = new Label
            {
                Text = $"Nota: {new string('☆', recenzie.NumarNota)}",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.DarkGoldenrod,
                AutoSize = true,
                Location = new Point(10, 40)
            };

            Label labelTextRecenzie = new Label
            {
                Text = recenzie.TextRecenzie,
                Font = new Font("Segoe UI", 12, FontStyle.Italic | FontStyle.Bold),
                ForeColor = Color.DimGray,
                MaximumSize = new Size(panelRecenzie.Width - 20, 0),
                AutoSize = true,
                Location = new Point(10, 65)
            };

            Label labelDataRecenziei = new Label
            {
                Text = recenzie.DataRecenziei.ToString("dd MMM yyyy"),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(panelRecenzie.Width - 110, panelRecenzie.Height - 30)
            };

            Button btnVeziDetaliiMonument = new Button
            {
                Text = "🏰 Vezi detalii monument",
                Location = new Point(10, 120),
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

            Button btnStergeRecenzie = new Button
            {
                Text = "🗑 Șterge",
                Location = new Point(260, 120),
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(255, 112, 67),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnStergeRecenzie.FlatAppearance.BorderSize = 0;
            btnStergeRecenzie.Click += (s, e) =>
            {
                var confirmStergere = MessageBox.Show("Ești sigur că vrei să ștergi această recenzie?", "Confirmare ștergere recenzie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmStergere == DialogResult.Yes)
                {
                    StergeRecenzie(recenzie);
                    flowLayoutPanelRecenzii.Controls.Remove(panelRecenzie);
                }
            };

            Label pictogramaMonument = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 20),
                Location = new Point(panelRecenzie.Width - 70, 5),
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

            panelRecenzie.Controls.Add(labelDenumireMonument);
            panelRecenzie.Controls.Add(labelNotaRecenzie);
            panelRecenzie.Controls.Add(labelTextRecenzie);
            panelRecenzie.Controls.Add(labelDataRecenziei);
            panelRecenzie.Controls.Add(btnVeziDetaliiMonument);
            panelRecenzie.Controls.Add(btnStergeRecenzie);
            panelRecenzie.Controls.Add(pictogramaMonument);

            flowLayoutPanelRecenzii.Controls.Add(panelRecenzie);

            return panelRecenzie;
        }

        private void txtNumeMonument_TextChanged(object sender, EventArgs e)
        {
            string cautareNume = txtNumeMonument.Text.ToLower();

            flowLayoutPanelRecenzii.Controls.Clear();

            foreach (var recenzie in listaRecenziiUtilizator)
            {
                bool potrivireNume = string.IsNullOrWhiteSpace(cautareNume) ||
                                    recenzie.Monument.DenumireMonument.ToLower().Contains(cautareNume);

                if (potrivireNume)
                {
                    flowLayoutPanelRecenzii.Controls.Add(recenziePanel(recenzie.Monument, recenzie));
                }
            }

            if (flowLayoutPanelRecenzii.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de recenzii care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelRecenzii.ClientSize
                };

                flowLayoutPanelRecenzii.Controls.Add(labelListaGoala);
            }
        }

        private void txtNumeMonument_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !"ăîâșțĂÎÂȘȚ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void filtreazaRecenziiStele()
        {
            flowLayoutPanelRecenzii.Controls.Clear();

            foreach (var recenzie in listaRecenziiUtilizator)
            {
               bool indeplinesteNota = notaRecenzie == 0 || recenzie.NumarNota == notaRecenzie;

                if (indeplinesteNota)
                {
                    flowLayoutPanelRecenzii.Controls.Add(recenziePanel(recenzie.Monument, recenzie));
                }
            }

            if (flowLayoutPanelRecenzii.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai nicio recenzie care să îndeplinească criteriile!",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.Black,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = flowLayoutPanelRecenzii.ClientSize
                };
                flowLayoutPanelRecenzii.Controls.Add(labelListaGoala);
            }
        }

        private void afisarePanelFiltrareNota()
        {
            panelPotential_Situatie.Controls.Clear();

            FlowLayoutPanel notaRecenzieStele = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };
            notaRecenzieStele.Controls.Add(genereazaSteleRecenzie());

            panelPotential_Situatie.Controls.Add(notaRecenzieStele);
        }

        private FlowLayoutPanel genereazaSteleRecenzie()
        {
            FlowLayoutPanel linieStelute = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(10, 5, 10, 5),
                BorderStyle = BorderStyle.None,
                BackColor = Color.Transparent
            };

            Label labelEticheta = new Label
            {
                Text = "Filtrează după nota recenziei: ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 7, 10, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Left,
                ForeColor = Color.Black
            };

            FlowLayoutPanel panelStele = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0),
                MaximumSize = new Size(200, 40),
                AutoScroll = false
            };

            for (int i = 0; i < 5; i++)
            {
                Label star = new Label
                {
                    Text = "☆",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.Gray,
                    Tag = i + 1,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(2),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(30, 30)
                };

                star.MouseEnter += (s, e) => 
                    steleSelectate(panelStele.Controls, (int)((Label)s).Tag);

                star.MouseLeave += (s, e) =>
                    steleSelectate(panelStele.Controls, notaRecenzie);

                star.Click += (s, e) =>
                {
                    int valoareNoua = (int)((Label)s).Tag;
                    notaRecenzie = (notaRecenzie == valoareNoua) ? 0 : valoareNoua;
                    steleSelectate(panelStele.Controls, notaRecenzie);
                    filtreazaRecenziiStele();
                };

                panelStele.Controls.Add(star);
            }

            linieStelute.Controls.Add(labelEticheta);
            linieStelute.Controls.Add(panelStele);

            return linieStelute;
        }

        private void steleSelectate(Control.ControlCollection stele, int limitaMax)
        {
            foreach (Control ctrl in stele)
            {
                if (ctrl is Label stea && stea.Tag is int index)
                {
                    stea.ForeColor = index <= limitaMax ? Color.Gold : Color.Gray;
                }
            }
        }

        private void StergeRecenzie(Recenzie recenzie)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumentBD.StergeRecenzie(recenzie.Utilizator.IdUtilizator, recenzie.IdMonument);

            listaRecenziiUtilizator.Remove(recenzie);
            listaRecenzii();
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

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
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
