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
using System.Diagnostics;

namespace MonuCare_Aplicatia
{
    public partial class Pagina_principala : Form
    {
        private List<Monument> listaMonumente = new List<Monument>();

        private int stelePotentialTuristic = 0;
        private int steleSituatieActuala = 0;

        private Point ultimaPozitieCursor;

        public Pagina_principala()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Pagina_principala_Load(object sender, EventArgs e)
        {
            int IdUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            MonumentBD monumentDB = new MonumentBD();
            listaMonumente = monumentDB.GetMonumenteRecomandari(IdUtilizator);

            if(listaMonumente.Count == 0)
            {
                listaMonumente = monumentDB.GetToateMonumente();
            }

            afiseazaListaMonumente(listaMonumente);
            incarcaTaguriMonumente();
            afisarePanelPotentialTuristic_SituatieActuala();
            conditieButoaneUtilizator(); 
            modificareButoane();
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

        private Panel monumentPanel(Monument monument)
        {
            MonumentBD monumentDB = new MonumentBD();

            MarginiPanel panelMonument = new MarginiPanel();
            panelMonument.Size = new Size(340, 340);
            panelMonument.BorderStyle = BorderStyle.None;
            panelMonument.Margin = new Padding(10);
            panelMonument.BackColor = Color.FromArgb(203, 186, 173);

            TableLayoutPanel tableLayout = new TableLayoutPanel();
            tableLayout.RowCount = 4;
            tableLayout.ColumnCount = 1;
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15));

            MarginiPanel panelPoza = new MarginiPanel();
            panelPoza.Dock = DockStyle.Top;
            panelPoza.Size = new Size(250, 250);

            PictureBox pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.Padding = new Padding(5);
            pictureBox.BorderStyle = BorderStyle.None;

            List<Imagine> imagini = monumentDB.GetImaginiMonument(monument.IdMonument);
            string calePoze = Path.Combine(Application.StartupPath, "Poze");
            string pozaDefault = Path.Combine(calePoze, "default_image.png");

            string caleImagine = (imagini.Count > 0 && !string.IsNullOrEmpty(imagini[0].DenumireFisier))
                                    ? Path.Combine(calePoze, imagini[0].DenumireFisier)
                                    : "";

            if (File.Exists(caleImagine))
            {
                pictureBox.Image = Image.FromFile(caleImagine);
            }
            else
            {
                pictureBox.Image = Image.FromFile(pozaDefault);
            }

            panelPoza.Controls.Add(pictureBox);

            Label labelDenumireMonument = new Label();
            labelDenumireMonument.Text = monument.DenumireMonument;
            labelDenumireMonument.TextAlign = ContentAlignment.MiddleCenter;
            labelDenumireMonument.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            labelDenumireMonument.Dock = DockStyle.Fill;
            labelDenumireMonument.BackColor = Color.FromArgb(203, 186, 173);
            labelDenumireMonument.ForeColor = Color.Black;

            Label labelDescriereMonument = new Label();
            labelDescriereMonument.Text = monument.DescriereMonument.Length > 100 ? monument.DescriereMonument.Substring(0, 100) + "..." : monument.DescriereMonument;
            labelDescriereMonument.TextAlign = ContentAlignment.MiddleCenter;
            labelDescriereMonument.Dock = DockStyle.Fill;
            labelDescriereMonument.Font = new Font("Segoe UI", 10);
            labelDescriereMonument.AutoEllipsis = true;
            labelDescriereMonument.BackColor = Color.FromArgb(203, 186, 173);
            labelDescriereMonument.ForeColor = Color.Black;

            Label labelLocatieMonument = new Label();
            labelLocatieMonument.Text = monument.Strada.DenumireStrada + "," + (monument.NumarStrada == 0 ? "-" : monument.NumarStrada.ToString()) + "," + monument.Localitate.DenumireLocalitate + "," + monument.Regiune.DenumireRegiune;
            labelLocatieMonument.TextAlign = ContentAlignment.MiddleCenter;
            labelLocatieMonument.Dock = DockStyle.Fill;
            labelLocatieMonument.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelLocatieMonument.AutoEllipsis = true;
            labelLocatieMonument.BackColor = Color.FromArgb(203, 186, 173);
            labelLocatieMonument.ForeColor = Color.Black;

            tableLayout.Controls.Add(panelPoza, 0, 0);
            tableLayout.Controls.Add(labelDenumireMonument, 0, 1);
            tableLayout.Controls.Add(labelLocatieMonument, 0, 2);
            tableLayout.Controls.Add(labelDescriereMonument, 0, 3);

            panelMonument.Controls.Add(tableLayout);
            configureazaClickMonument(panelMonument, panelMonumentClick, monument);
            panelMonument.Cursor = Cursors.Hand;

            return panelMonument;
        }

        private void panelMonumentClick(object sender, EventArgs e)
        {
            if (sender is Control clickedControl && clickedControl.Tag is Monument monumentSelectat)
            {
                VizualizareMonument vizualizareMonument_forms = new VizualizareMonument(monumentSelectat);
                vizualizareMonument_forms.Show();
                this.Hide();
            }
        }

        private void configureazaClickMonument(Control parent, EventHandler handler, object tag)
        {
            parent.Tag = tag;
            parent.Click += handler;

            foreach (Control child in parent.Controls)
            {
                configureazaClickMonument(child, handler, tag);
            }
        }

        private void afiseazaListaMonumente(List<Monument> monumente)
        {
            flowLayoutPanelListaMonumente.Controls.Clear();
            flowLayoutPanelListaMonumente.AutoScroll = true;
            flowLayoutPanelListaMonumente.WrapContents = true;
            flowLayoutPanelListaMonumente.AutoSize = false;
            flowLayoutPanelListaMonumente.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanelListaMonumente.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            foreach (var monument in monumente)
            {
                var panelMonument = monumentPanel(monument);
                flowLayoutPanelListaMonumente.Controls.Add(panelMonument);
            }
        }

        private void txtNumeMonument_TextChanged(object sender, EventArgs e)
        {
            flowLayoutPanelListaMonumente.Controls.Clear();

            string cautareNume = txtNumeMonument.Text.ToLower();

            foreach (var monument in listaMonumente)
            {
                bool potrivireNume = string.IsNullOrWhiteSpace(cautareNume) ||
                                    monument.DenumireMonument.ToLower().Contains(cautareNume);

                if (potrivireNume)
                {
                    flowLayoutPanelListaMonumente.Controls.Add(monumentPanel(monument));
                }
            }

            if (flowLayoutPanelListaMonumente.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                    Text = "Nu ai niciun monument în lista de monumente care să îndeplinească criteriile!",
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = flowLayoutPanelListaMonumente.ClientSize
                };

                flowLayoutPanelListaMonumente.Controls.Add(labelListaGoala);
            }
        }

        private void txtLocatieMonument_TextChanged(object sender, EventArgs e)
        {
            flowLayoutPanelListaMonumente.Controls.Clear();

            string cautareLocatie = txtLocatieMonument.Text.ToLower();

            foreach (var monument in listaMonumente)
            {
                string strada = monument.Strada.DenumireStrada ?? "";
                string localitate = monument.Localitate.DenumireLocalitate ?? "";
                string regiune = monument.Regiune.DenumireRegiune ?? "";

                bool potrivireLocatie = string.IsNullOrWhiteSpace(cautareLocatie) || strada.ToLower().Contains(cautareLocatie) ||
                                       localitate.ToLower().Contains(cautareLocatie) || regiune.ToLower().Contains(cautareLocatie);

                if (potrivireLocatie)
                {
                    flowLayoutPanelListaMonumente.Controls.Add(monumentPanel(monument));
                }
            }

             if (flowLayoutPanelListaMonumente.Controls.Count == 0)
             {
                 Label labelListaGoala = new Label
                 {
                     Text = "Nu există niciun monument în lista de monumente care să îndeplinească criteriile selectate!",
                     ForeColor = Color.Black,
                     Font = new Font("Segoe UI", 14, FontStyle.Bold),
                     AutoSize = false,
                     TextAlign = ContentAlignment.MiddleCenter,
                     Size = flowLayoutPanelListaMonumente.ClientSize
                 };

                 flowLayoutPanelListaMonumente.Controls.Add(labelListaGoala);
             }    
        }

        private void txtNumeMonument_KeyPress(object sender, KeyPressEventArgs e)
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

        private void filtreazaMonumenteStele()
        {
            flowLayoutPanelListaMonumente.Controls.Clear();

            foreach (var monument in listaMonumente)
            {
                bool indeplinestePotential = stelePotentialTuristic == 0 || monument.PotentialTuristic == stelePotentialTuristic;
                bool indeplinesteSituatie = steleSituatieActuala == 0 || monument.SituatieActuala == steleSituatieActuala;

                if (indeplinestePotential && indeplinesteSituatie)
                {
                    flowLayoutPanelListaMonumente.Controls.Add(monumentPanel(monument));
                }
            }

            if (flowLayoutPanelListaMonumente.Controls.Count == 0)
            {
                Label labelListaGoala = new Label
                {
                     Text = "Nu există niciun monument în lista de monumente care să îndeplinească criteriile selectate!",
                     Font = new Font("Segoe UI", 14, FontStyle.Bold),
                     ForeColor = Color.Black,
                     TextAlign = ContentAlignment.MiddleCenter,
                     AutoSize = false,
                     Size = flowLayoutPanelListaMonumente.ClientSize
                };

                flowLayoutPanelListaMonumente.Controls.Add(labelListaGoala);
             }
        }

        private void incarcaTaguriMonumente()
        {
            flowLayoutPanelTag.Controls.Clear();
            flowLayoutPanelTag.AutoScroll = true;
            flowLayoutPanelTag.WrapContents = true;
            flowLayoutPanelTag.AutoSize = false;
            flowLayoutPanelTag.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanelTag.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            MonumentBD monumentDB = new MonumentBD();
            List<Tag> taguri = monumentDB.GetToateTagurile();

            Button btnToate = new Button()
            {
                Text = "Toate",
                Tag = null,
                BackColor = Color.FromArgb(203, 186, 173),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(80, 30),
                Margin = new Padding(5),
                Cursor = Cursors.Hand,
            };
            btnToate.FlatAppearance.BorderSize = 0;

            btnToate.Click += (s, e) => {
                afiseazaListaMonumente(listaMonumente);

                foreach (Control ctrl in flowLayoutPanelTag.Controls)
                {
                    if (ctrl is Button btn)
                    {
                        btn.BackColor = Color.FromArgb(203, 186, 173);
                        btn.ForeColor = Color.White;
                    }
                }

                btnToate.BackColor = Color.Transparent;
                btnToate.ForeColor = Color.White;
            };

            foreach (Tag tag in taguri)
            {
                Button btnTag = new Button()
                {
                    Text = $"#{tag.DenumireTag}",
                    Tag = tag,
                    BackColor = Color.FromArgb(203, 186, 173),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Size = new Size(100, 30),
                    Margin = new Padding(5),
                    Cursor = Cursors.Hand,
                    AutoSize = true
                };
                btnTag.FlatAppearance.BorderSize = 0;

                btnTag.Click += (s, e) => {
                    foreach (Control ctrl in flowLayoutPanelTag.Controls)
                    {
                        if (ctrl is Button btn)
                        {
                            btn.BackColor = Color.FromArgb(203, 186, 173);
                            btn.ForeColor = Color.White;
                        }
                    }

                    btnTag.BackColor = Color.Transparent;
                    btnTag.ForeColor = Color.White;

                    List<Monument> monumenteFiltrate = monumentDB.GetMonumentTag(tag.DenumireTag);
                    afiseazaListaMonumente(monumenteFiltrate);

                    if (flowLayoutPanelListaMonumente.Controls.Count == 0)
                    {
                        Label labelListaGoala = new Label
                        {
                            Text = "Nu ai niciun monument în lista de monumente disponibilă care să îndeplinească criteriile!",
                            Font = new Font("Segoe UI", 14, FontStyle.Bold),
                            ForeColor = Color.Black,
                            TextAlign = ContentAlignment.MiddleCenter,
                            AutoSize = false,
                            Size = flowLayoutPanelListaMonumente.ClientSize
                        };

                        flowLayoutPanelListaMonumente.Controls.Add(labelListaGoala);
                    }
                };

                flowLayoutPanelTag.Controls.Add(btnToate);
                flowLayoutPanelTag.Controls.Add(btnTag);
            }
        }

        private void afisarePanelPotentialTuristic_SituatieActuala()
        {
            panelPotential_Situatie.Controls.Clear();
            panelPotential_Situatie.Controls.Add(genereazaRandStele("Potențial turistic:", true));
            panelPotential_Situatie.Controls.Add(genereazaRandStele("Situație actuală:", false));
        }

        private FlowLayoutPanel genereazaRandStele(string eticheta, bool estePentruPotential)
        {
            FlowLayoutPanel linieStelute = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(10),
                Dock = DockStyle.Top
            };

            Label labelEticheta = new Label
            {
                Text = eticheta,
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Margin = new Padding(0, 5, 10, 0),
                ForeColor = Color.White
            };

            FlowLayoutPanel panelStea = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoScroll = false,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Size = new Size(180, 30),                  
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
            flowLayoutPanelListaMonumente.Controls.Clear();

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
                foreach (var monument in listaMonumente)
                {
                    flowLayoutPanelListaMonumente.Controls.Add(monumentPanel(monument));
                }
            }
            else
            {
                foreach (var monument in listaMonumente)
                {
                    if (checkBoxSelectat.Contains(monument.TipMonument.IdTipMonument))
                    {
                        flowLayoutPanelListaMonumente.Controls.Add(monumentPanel(monument));
                    }
                    
                };

                if (flowLayoutPanelListaMonumente.Controls.Count == 0)
                {
                    Label labelListaGoala = new Label
                    {
                        Text = "Nu ai niciun monument în lista de monumente disponibilă care să îndeplinească criteriile!",
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.Black,
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoSize = false,
                        Size = flowLayoutPanelListaMonumente.ClientSize
                    };

                    flowLayoutPanelListaMonumente.Controls.Add(labelListaGoala);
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

        private void modificareButoane()
        {
            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;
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

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Favorite favorite_forms = new Favorite(idUtilizator); 
            favorite_forms.Show();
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

        private void panelCăutareTop_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }

        private void panelCăutareTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }
    }
}
