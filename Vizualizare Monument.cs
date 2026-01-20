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

namespace MonuCare_Aplicatia
{
    public partial class VizualizareMonument : Form
    {
        private List<Imagine> listaImaginiMonument = new List<Imagine>();
        private int indexImagineCurenta = 0;

        private List<Label> steleRecenzie = new List<Label>();
        private int notaRecenzieSelectata = 5;

        private Monument monumentVizualizat;

        private Point ultimaPozitieCursor;

        public VizualizareMonument(Monument monument)
        {
            InitializeComponent();

            monumentVizualizat = monument;

            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void VizualizareMonument_Load(object sender, EventArgs e)
        {
            MonumentBD monumentBD = new MonumentBD();
            monumentBD.SalveazaInIstoric(monumentVizualizat.IdMonument, UtilizatorLogat.UtilizatorCurent.IdUtilizator);
            monumentVizualizat = monumentBD.GetMonumentID(monumentVizualizat.IdMonument);

            afiseazaDetaliiMonument();
            afiseazaImagineMonument();
            afiseazaTaguri();
            afiseazaRecenzii();

            conditieTipUtilizator();
            adaugaZonaAdaugareRecenzie();
            butonulFavorite();
            butonulMesaje(monumentVizualizat.IdMonument);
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

        private void afiseazaDetaliiMonument()
        {
            flowLayoutPanelDetaliiMonument.Controls.Clear();

            TableLayoutPanel tableLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                Dock = DockStyle.Top,
                Margin = new Padding(10),
                MaximumSize = new Size(flowLayoutPanelDetaliiMonument.Width - 40, 0)
            };

            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            void adaugaRandInformatie(string pictograma, string eticheta, string valoare, bool multiline = false)
            {
                Label labelSpatiuPictograma = new Label
                {
                    Text = pictograma + " " + eticheta,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = true,
                    Anchor = AnchorStyles.Left,
                    Margin = new Padding(0, 20, 0, 5)
                };

                Control valoriDetalii;
                if (multiline)
                {
                    valoriDetalii = new TextBox
                    {
                        Text = valoare,
                        Font = new Font("Segoe UI", 14, FontStyle.Regular),
                        Multiline = true,
                        ReadOnly = true,
                        BorderStyle = BorderStyle.None,
                        BackColor = flowLayoutPanelDetaliiMonument.BackColor,
                        Width = 400,
                        Height = 70,
                        WordWrap = true,
                        Margin = new Padding(0, 20, 0, 5)
                    };
                }
                else
                {
                    valoriDetalii = new Label
                    {
                        Text = valoare,
                        Font = new Font("Segoe UI", 14, FontStyle.Regular),
                        AutoSize = true,
                        Anchor = AnchorStyles.Left,
                        Margin = new Padding(0, 20, 0, 5)
                    };
                }

                int indexRand = tableLayout.RowCount++;
                tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tableLayout.Controls.Add(labelSpatiuPictograma, 0, indexRand);
                tableLayout.Controls.Add(valoriDetalii, 1, indexRand);

                Panel separator = new Panel
                {
                    Height = 1,
                    Dock = DockStyle.Top,
                    BackColor = Color.LightGray,
                    Margin = new Padding(0, 10, 0, 20)
                };
                tableLayout.RowCount++;
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
                tableLayout.SetColumnSpan(separator, 2);
                tableLayout.Controls.Add(separator, 0, tableLayout.RowCount - 1);
            }

            void adaugaRandCuStele(string pictograma, string eticheta, int nota)
            {
                Label labelSpatiuPictograma = new Label
                {
                    Text = pictograma + " " + eticheta,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    AutoSize = true,
                    Anchor = AnchorStyles.Left,
                    Margin = new Padding(0, 20, 0, 5)
                };

                Label labelStele = GenereazaLabelStele(nota);

                int indexRand = tableLayout.RowCount++;
                tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tableLayout.Controls.Add(labelSpatiuPictograma, 0, indexRand);
                tableLayout.Controls.Add(labelStele, 1, indexRand);
            }

            Label GenereazaLabelStele(int nota)
            {
                string stelute = new string('★', nota) + new string('☆', 5 - nota);
                return new Label
                {
                    Text = stelute,
                    Font = new Font("Segoe UI", 14),
                    AutoSize = true,
                    Anchor = AnchorStyles.Left,
                    Margin = new Padding(0, 10, 0, 0),
                    ForeColor = Color.Goldenrod
                };
            }

            adaugaRandInformatie("🏷️", "Denumire:", monumentVizualizat.DenumireMonument);
            adaugaRandInformatie("📝", "Descriere:", monumentVizualizat.DescriereMonument, true); 
            adaugaRandInformatie("📐", "Suprafață:", monumentVizualizat.Suprafata + " mp");
            adaugaRandInformatie("🏛️", "Tip monument:", monumentVizualizat.TipMonument.DenumireTipMonument);
            adaugaRandCuStele("🏗️", "Situație actuală:", monumentVizualizat.SituatieActuala);
            adaugaRandCuStele("🗺️", "Potențial turistic:", monumentVizualizat.PotentialTuristic); 
            adaugaRandInformatie("🛣️", "Strada:", $"{monumentVizualizat.Strada.DenumireStrada} nr. {(monumentVizualizat.NumarStrada == 0 ? "-" : monumentVizualizat.NumarStrada.ToString())}");
            adaugaRandInformatie("🏙️", "Localitate:", monumentVizualizat.Localitate.DenumireLocalitate);
            adaugaRandInformatie("🌍", "Regiune:", monumentVizualizat.Regiune.DenumireRegiune);

            flowLayoutPanelDetaliiMonument.Controls.Add(tableLayout);
        }

        private void afiseazaTaguri()
        {
            MonumentBD monumentBD = new MonumentBD();
            List<Tag> taguri = monumentBD.GetTaguriMonument(monumentVizualizat.IdMonument);

            if (taguri.Count == 0)
                return;

            Label labelTitluTaguri = new Label
            {
                Text = "🏷️ Tag-uri asociate:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(10, 10, 0, 5)
            };

            FlowLayoutPanel panelTaguri = new FlowLayoutPanel
            {
                AutoSize = false,              
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(10, 0, 20, 10),
                Padding = new Padding(5)
            };

            foreach (var tag in taguri)
            {
                Label labelTag = new Label
                {
                    Text = $"#{tag.DenumireTag}",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10, FontStyle.Regular),
                    ForeColor = Color.Black,
                    BackColor = Color.Transparent,
                    Padding = new Padding(10, 5, 10, 5),
                    Margin = new Padding(5),
                    BorderStyle = BorderStyle.None
                };

                panelTaguri.Controls.Add(labelTag);
            }

            flowLayoutPanelDetaliiMonument.Controls.Add(labelTitluTaguri);
            flowLayoutPanelDetaliiMonument.Controls.Add(panelTaguri);
        }

        private void butonulFavorite()
        {
            Button btnAdaugaLaFavorite = new Button
            {
                Text = "❤",
                Font = new Font("Segoe UI Emoji", 16f),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.Transparent,
                Size = new Size(100, 50)
            };

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(btnAdaugaLaFavorite, "Adaugă la favorite!");

            btnAdaugaLaFavorite.Click += (s, e) =>
            {
                int IdUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;
                MonumentBD monumentBD = new MonumentBD();
                string mesaj = monumentBD.AdaugaMonumentFavorit(monumentVizualizat.IdMonument, IdUtilizator);
                MessageBox.Show(mesaj, "Favorit", MessageBoxButtons.OK, MessageBoxIcon.Information );
            };

            flowLayoutPanelMesaje.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanelMesaje.Controls.Add(btnAdaugaLaFavorite);
        }

        private void butonulMesaje(int idMonument)
        {
            Button btnMesajePrivate = new Button
            {
                Text = "📩 Mesaje",
                Font = new Font("Segoe UI", 16f),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.Transparent,
                Size = new Size(100, 50)
            };

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(btnMesajePrivate, "Trimite mesaj proprietarului!");

            btnMesajePrivate.Click += async (s, e) =>
            {
                try
                {
                    int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;
                    var proprietarMonument = new MonumentBD().GetProprietarMonument(idMonument);
                    int idConversatie;

                    if (proprietarMonument == null)
                    {
                        MessageBox.Show("Proprietarul monumentului nu a fost găsit.");
                        return;
                    }

                    if (idUtilizator == proprietarMonument.IdUtilizator)
                    {
                        MessageBox.Show("Nu poți începe o conversație cu tine însuți.");
                        return;
                    }

                    var conversatieExistenta = new MonumentBD().GetConversatieIntreUtilizatori(
                        idUtilizator,
                        proprietarMonument.IdUtilizator,
                        idMonument);

                    if (conversatieExistenta == null || conversatieExistenta.IdConversatie == 0)
                    {
                        var conversatieNoua = new Conversatie
                        {
                            Expeditor = new Utilizator { IdUtilizator = idUtilizator },
                            Destinatar = new Utilizator { IdUtilizator = proprietarMonument.IdUtilizator },
                            Monument = new Monument { IdMonument = idMonument }
                        };

                        idConversatie = new MonumentBD().CreeazaConversatie(conversatieNoua);
                    }
                   
                    Mesaje mesajeForm = new Mesaje(idUtilizator);
                    mesajeForm.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare: {ex.Message}\n{ex.StackTrace}");
                }
            };

            if (UtilizatorLogat.UtilizatorCurent.TipUtilizator.IdTipUtilizator == 1 || UtilizatorLogat.UtilizatorCurent.TipUtilizator.IdTipUtilizator == 2)
            {
                btnMesajePrivate.Visible = true;
            }
            else
            {
                btnMesajePrivate.Visible = false;
            }

            flowLayoutPanelMesaje.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanelMesaje.Controls.Add(btnMesajePrivate);
        }

        private void afiseazaRecenzii()
        {
            flowLayoutRecenzii.AutoScroll = true;
            flowLayoutRecenzii.Controls.Clear();

            MonumentBD monumentBD = new MonumentBD();
            List<Recenzie> recenzii = monumentBD.GetRecenziiMonument(monumentVizualizat.IdMonument);

            foreach (var recenzie in recenzii)
            {
                Panel panelRecenzie = new Panel
                {
                    Width = flowLayoutRecenzii.ClientSize.Width - 50,
                    Height = 90,
                    BackColor = Color.Transparent,
                    BorderStyle = BorderStyle.None,
                    Margin = new Padding(8)
                };

                if (recenzie.Utilizator.IdUtilizator == UtilizatorLogat.UtilizatorCurent.IdUtilizator)
                {
                    Button btnSterge = new Button
                    {
                        Text = "🗑️",
                        Font = new Font("Segoe UI", 12),
                        BackColor = Color.Transparent,
                        ForeColor = Color.Red,
                        Width = 60,
                        Dock = DockStyle.Right,
                        Margin = new Padding(0)
                    };

                    btnSterge.Click += (s, e) =>
                    {
                        if (MessageBox.Show("Ești sigur că vrei să ștergi această recenzie?", "Confirmare ștergere", MessageBoxButtons.YesNo)
                            == DialogResult.Yes)
                        {
                            monumentBD.StergeRecenzie(recenzie.Utilizator.IdUtilizator, recenzie.IdMonument);
                            afiseazaRecenzii();
                        }
                    };

                    panelRecenzie.Controls.Add(btnSterge);
                }

                Label labelUtilizator = new Label
                {
                    Text = $"{recenzie.NumeUtilizator} · {recenzie.DataRecenziei:dd/MM/yyyy} · {recenzie.Utilizator.TipUtilizator.DenumireTipUtilizator} ",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(10, 10)
                };

                labelUtilizator.Width = panelRecenzie.Width - 20;

                Label notaLabel = new Label
                {
                    Text = new string('★', recenzie.NumarNota) + new string('☆', 5 - recenzie.NumarNota),
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.Goldenrod,
                    AutoSize = true,
                    Location = new Point(10, labelUtilizator.Bottom + 4)
                };

                Label labelContinutText = new Label
                {
                    Text = recenzie.TextRecenzie,
                    Font = new Font("Segoe UI", 10),
                    AutoSize = false,
                    Size = new Size(panelRecenzie.Width - 100, 40),
                    Location = new Point(10, notaLabel.Bottom + 4)
                };

                panelRecenzie.Controls.Add(labelContinutText);
                panelRecenzie.Controls.Add(notaLabel);
                panelRecenzie.Controls.Add(labelUtilizator);

                flowLayoutRecenzii.Controls.Add(panelRecenzie);
            }
        }

        private void adaugaZonaAdaugareRecenzie()
        {
            Panel panelAdaugaRecenzie = new Panel
            {
                Width = 500,
                Height = 190, 
                BackColor = Color.Transparent,
                Margin = new Padding(8),
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.None
            };

            TextBox txtRecenzie = new TextBox
            {
                Multiline = true,
                Width = 630,
                Height = 130,
                Location = new Point(10, 20), 
                Font = new Font("Segoe UI", 14),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(128, 138, 122)
            };

            for (int i = 1; i <= 5; i++)
            {
                Label star = new Label
                {
                    Text = "☆",
                    Font = new Font("Segoe UI", 20),
                    Location = new Point(30 + (i - 1) * 35, 150),
                    AutoSize = true,
                    Cursor = Cursors.Hand,
                    Tag = i,
                    ForeColor = Color.Gray
                };

                star.Click += (s, e) =>
                {
                    notaRecenzieSelectata = (int)((Label)s).Tag;
                    actualizeazaStelute(notaRecenzieSelectata);
                };

                steleRecenzie.Add(star);
                panelAdaugaRecenzie.Controls.Add(star);
            }

            actualizeazaStelute(notaRecenzieSelectata);

            btnPosteaza.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtRecenzie.Text))
                {
                    MessageBox.Show("Te rugăm să completezi textul recenziei.");
                    return;
                }

                MonumentBD monumentBD = new MonumentBD();
                bool succes = monumentBD.AdaugaRecenzieMonument(
                    monumentVizualizat.IdMonument,
                    UtilizatorLogat.UtilizatorCurent.IdUtilizator,
                    notaRecenzieSelectata,
                    txtRecenzie.Text
                );

                if (succes)
                {
                    MessageBox.Show("Recenzia a fost adăugată cu succes!");
                    afiseazaRecenzii();

                    txtRecenzie.Text = "";
                    notaRecenzieSelectata = 5;
                    actualizeazaStelute(notaRecenzieSelectata);
                }
                else
                {
                    MessageBox.Show("A apărut o eroare la adăugarea recenziei.");
                }
            };

            panelAdaugaRecenzie.Controls.Add(txtRecenzie);
            panelAdaugaRecenzie.Controls.Add(btnPosteaza);

            panelScriereRecenzie.Controls.Add(panelAdaugaRecenzie);
        }

        private void actualizeazaStelute(int nota)
        {
            for (int i = 0; i < steleRecenzie.Count; i++)
            {
                if (i < nota)
                {
                    steleRecenzie[i].Text = "★";
                    steleRecenzie[i].ForeColor = Color.Gold;
                }
                else
                {
                    steleRecenzie[i].Text = "☆";
                    steleRecenzie[i].ForeColor = Color.Gray;
                }
            }
        }

        private void btnSageataInainte_Click(object sender, EventArgs e)
        {
            if (listaImaginiMonument.Count == 0)
                return;

            indexImagineCurenta--;
            if (indexImagineCurenta < 0) 
            { 
                indexImagineCurenta = listaImaginiMonument.Count - 1;
                afiseazaImagineLaIndex(indexImagineCurenta);
            }
        }

        private void btnSageataInapoi_Click(object sender, EventArgs e)
        {
            if (listaImaginiMonument.Count == 0)
                return;

            indexImagineCurenta++;
            if (indexImagineCurenta >= listaImaginiMonument.Count)
            {
                indexImagineCurenta = 0; 
                afiseazaImagineLaIndex(indexImagineCurenta);
            }
        }   

        private void afiseazaImagineMonument()
        {
            MonumentBD monumentBD = new MonumentBD();
            listaImaginiMonument = monumentBD.GetImaginiMonument(monumentVizualizat.IdMonument);

            if (listaImaginiMonument.Count > 0)
            {
                indexImagineCurenta = 0;
                afiseazaImagineLaIndex(indexImagineCurenta);
            }
            else
            {
                pictureBoxMonument.Image = null;
                pictureBoxMonument.BackColor = Color.LightGray;
            }
        }

        private void afiseazaImagineLaIndex(int index)
        {
            if (index >= 0 && index < listaImaginiMonument.Count && File.Exists(listaImaginiMonument[index].DenumireFisier))
            {
                pictureBoxMonument.Image = Image.FromFile(listaImaginiMonument[index].DenumireFisier);
            }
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

        private void btnMesaje_Click(object sender, EventArgs e)
        {
            int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

            Mesaje mesaje_forms = new Mesaje(idUtilizator);
            mesaje_forms.Show();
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

        private void panelFundal_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }

        private void panelFundal_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }
    }
}
