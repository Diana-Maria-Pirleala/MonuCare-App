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
using System.Xml;

namespace MonuCare_Aplicatia
{
    public partial class Favorite : Form
    {
        private List<Favorit> monumenteFavorite;

        private int IdUtilizator;

        private int stelePotentialTuristic = 0;
        private int steleSituatieActuala = 0;

        private Point ultimaPozitieCursor;

        public Favorite(int idUtilizator)
        {
            InitializeComponent();

            IdUtilizator = idUtilizator;

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Favorite_Load(object sender, EventArgs e)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumenteFavorite = monumentBD.GetMonumenteFavorite(IdUtilizator);

            conditieTipUtilizator();
            listaFavorite();
            modificareButoane();
            afisarePanelPotentialTuristic_SituatieActuala();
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

        private void listaFavorite()
        {
            flowLayoutPanelMonumente.Controls.Clear();
            flowLayoutPanelMonumente.AutoScroll = true;

            foreach (Favorit favorit in monumenteFavorite)
            {
                flowLayoutPanelMonumente.Controls.Add(afiseazaMonument(favorit.Monument, favorit));
            }

            if (monumenteFavorite.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument adăugat în lista de favorite!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelMonumente.ClientSize
                };

                flowLayoutPanelMonumente.Controls.Add(labelListaGoala);
                return;
            }
        }

        private Panel afiseazaMonument(Monument monument, Favorit favorit)
        {
            MarginiPanel panelMonument = new MarginiPanel
            {
                Width = 1150,
                Height = 150,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 245, 220),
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
                Width = 500,
                Height = 30,
                Location = new Point(140, 10)
            };

            Label labelLocalizareMonument = new Label
            {
                Text = $"{monument.Strada.DenumireStrada}, {(monument.NumarStrada == 0 ? "-" : monument.NumarStrada.ToString())}, {monument.Localitate.DenumireLocalitate}, {monument.Regiune.DenumireRegiune}",
                Width = 700,
                Location = new Point(140, 55)
            };

            Label labelDataAdaugare = new Label
            {
                Text = favorit.DataAdaugare.ToString("dd MMM yyyy"),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(1040, 120),
                AutoSize = true,
            };

            Button btnVeziDetaliiMonument = new Button
            {
                Text = "🏰 Vezi detalii monument",
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Location = new Point(140, 90),
                Width = 220,
                Height = 35,
                FlatStyle = FlatStyle.Flat
            };
            btnVeziDetaliiMonument.FlatAppearance.BorderSize = 0;
            btnVeziDetaliiMonument.Click += (s, e) => {
                VizualizeazaDetaliiMonument(monument);
            };

            Button btnStergeMonument = new Button
            {
                Text = "🗑 Șterge",
                BackColor = Color.FromArgb(255, 112, 67),
                ForeColor = Color.White,
                Location = new Point(390, 90),
                Width = 100,
                Height = 35,
                FlatStyle = FlatStyle.Flat
            };
            btnStergeMonument.FlatAppearance.BorderSize = 0;
            btnStergeMonument.Click += (s, e) =>
            {
                var confirmareStergere = MessageBox.Show("Ești sigur că vrei să elimini acest monument din lista ta de favorite?", "Confirmare eliminare", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmareStergere == DialogResult.Yes)
                {
                    StergeDeLaFavorite(favorit);
                    flowLayoutPanelMonumente.Controls.Remove(panelMonument);
                }
            };

            Label pictogramaMonument = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 20),
                BackColor = Color.Transparent,
                Location = new Point(panelMonument.Width - 120, 5)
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

            flowLayoutPanelMonumente.Controls.Add(panelMonument);

            return panelMonument;
        }

        private void txtDenumire_TextChanged(object sender, EventArgs e)
        {
            string cautareDenumire = txtDenumire.Text.ToLower();

            flowLayoutPanelMonumente.Controls.Clear();

            foreach (var favorit in monumenteFavorite)
            {
                bool potrivireDenumire = string.IsNullOrEmpty(cautareDenumire) || favorit.Monument.DenumireMonument.ToLower().Contains(cautareDenumire);

                if (potrivireDenumire)
                {
                    flowLayoutPanelMonumente.Controls.Add(afiseazaMonument(favorit.Monument, favorit));
                }
            }

            if (flowLayoutPanelMonumente.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de favorite care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelMonumente.ClientSize
                };
                flowLayoutPanelMonumente.Controls.Add(labelListaGoala);
            }
        }

        private void txtDenumire_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !"ăîâșțĂÎÂȘȚ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLocatie_TextChanged(object sender, EventArgs e)
        {
            string cautareLocatie = txtLocatie.Text.ToLower();

            flowLayoutPanelMonumente.Controls.Clear();

            foreach (var favorit in monumenteFavorite)
            {
                string strada = favorit.Monument.Strada.DenumireStrada ?? "";
                string localitate = favorit.Monument.Localitate.DenumireLocalitate ?? "";
                string regiune = favorit.Monument.Regiune.DenumireRegiune ?? "";

                bool potrivireLocatie = string.IsNullOrWhiteSpace(cautareLocatie) || 
                                        strada.ToLower().Contains(cautareLocatie) || 
                                        localitate.ToLower().Contains(cautareLocatie) ||
                                        regiune.ToLower().Contains(cautareLocatie);

                if (potrivireLocatie)
                {
                    flowLayoutPanelMonumente.Controls.Add(afiseazaMonument(favorit.Monument, favorit));
                }
            }

            if (flowLayoutPanelMonumente.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de favorite care să îndeplinească criteriile!",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.Black,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = flowLayoutPanelMonumente.ClientSize
                };

                flowLayoutPanelMonumente.Controls.Add(labelListaGoala);
            }
        }

        private void txtLocatie_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !"ăîâșțĂÎÂȘȚ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void filtreazaMonumenteStele()
        {
            flowLayoutPanelMonumente.Controls.Clear();

            foreach (var favorit in monumenteFavorite)
            {
                bool indeplinestePotential = stelePotentialTuristic == 0 || favorit.Monument.PotentialTuristic == stelePotentialTuristic;
                bool indeplinesteSituatie = steleSituatieActuala == 0 || favorit.Monument.SituatieActuala == steleSituatieActuala;

                if (indeplinestePotential && indeplinesteSituatie)
                {
                    flowLayoutPanelMonumente.Controls.Add(afiseazaMonument(favorit.Monument, favorit));
                }
            }

            if (flowLayoutPanelMonumente.Controls.Count == 0)
            { 
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de favorite care să îndeplinească criteriile!",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.Black,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = flowLayoutPanelMonumente.ClientSize
                };

                flowLayoutPanelMonumente.Controls.Add(labelListaGoala);
             }
        }

        private void afisarePanelPotentialTuristic_SituatieActuala()
        {
            panelPotential_Situatie.Controls.Clear();
            panelPotential_Situatie.Controls.Add(genereazaRandStele("Potential turistic:", true));
            panelPotential_Situatie.Controls.Add(genereazaRandStele("Situație actuală:", false));
        }

        private FlowLayoutPanel genereazaRandStele(string eticheta, bool estePentruPotential)
        {
            FlowLayoutPanel linieStelute = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(10),
                Dock = DockStyle.Top
            };

            Label labelEticheta = new Label
            {
                Text = eticheta,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 5, 10, 0),
                ForeColor = Color.White
            };

            FlowLayoutPanel panelStea = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0),
                MinimumSize = new Size(180, 30),
                Size = new Size(180, 30),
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
                    Margin = new Padding(3),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(30, 30)
                };

                star.MouseEnter += (s, e) =>
                    steleSelectate(panelStea.Controls, (int)((Label)s).Tag);

                star.MouseLeave += (s, e) =>
                {
                    int valoareCurenta = estePentruPotential ? stelePotentialTuristic : steleSituatieActuala;
                    steleSelectate(panelStea.Controls, valoareCurenta);
                };

                star.Click += (s, e) =>
                {
                    int valoareNoua = (int)((Label)s).Tag;

                    if (estePentruPotential)
                    {
                        stelePotentialTuristic = (stelePotentialTuristic == valoareNoua) ? 0 : valoareNoua;
                        steleSelectate(panelStea.Controls, stelePotentialTuristic);
                    }
                    else
                    {
                        steleSituatieActuala = (steleSituatieActuala == valoareNoua) ? 0 : valoareNoua;
                        steleSelectate(panelStea.Controls, steleSituatieActuala);
                    }

                    filtreazaMonumenteStele();
                };

                panelStea.Controls.Add(star);
            }

            linieStelute.Controls.Add(labelEticheta);
            linieStelute.Controls.Add(panelStea);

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

        private void filtreazaCheckBox()
        {
            flowLayoutPanelMonumente.Controls.Clear();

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
                foreach (var favorit in monumenteFavorite)
                {
                    flowLayoutPanelMonumente.Controls.Add(afiseazaMonument(favorit.Monument, favorit));
                }
            }
            else
            {
                foreach (var favorit in monumenteFavorite)
                {
                    if (checkBoxSelectat.Contains(favorit.Monument.TipMonument.IdTipMonument))
                    {
                        flowLayoutPanelMonumente.Controls.Add(afiseazaMonument(favorit.Monument, favorit));
                    }
                };

                if (flowLayoutPanelMonumente.Controls.Count == 0)
                {
                    Label labelListaGoala = new Label
                    {
                        Text = "Nu ai niciun monument în lista de favorite care să îndeplinească criteriile!",
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.Black,
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoSize = false,
                        Size = flowLayoutPanelMonumente.ClientSize
                    };

                    flowLayoutPanelMonumente.Controls.Add(labelListaGoala);
                    return;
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

        private void StergeDeLaFavorite(Favorit favorit)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumentBD.StergeMonumentFavorit(favorit.Monument.IdMonument, IdUtilizator);

            monumenteFavorite.Remove(favorit);
            listaFavorite();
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

        private void btnAcasa_Click(object sender, EventArgs e)
        {
            Pagina_principala acasa_forms = new Pagina_principala();
            acasa_forms.Show();
            this.Hide();
        }

        private void btnCont_Click(object sender, EventArgs e)
        {
            Vizualizare_Cont profilul_forms = new Vizualizare_Cont();
            profilul_forms.Show();
            this.Hide();
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            Favorite favorite_forms = new Favorite(IdUtilizator);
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

        private void btnHarta_Click(object sender, EventArgs e)
        {
            Harta harta_forms = new Harta();
            harta_forms.Show();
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

        private void btnMinimizare_Click_1(object sender, EventArgs e)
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
