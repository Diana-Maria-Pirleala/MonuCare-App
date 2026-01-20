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
    public partial class Mesaje : Form
    {
        private int IdUtilizator;

        private List<Conversatie> conversatii;
        private int conversatieCurentaID = -1;

        private List<Mesaj> mesaje;

        private Point ultimaPozitieCursor;

        public Mesaje(int idUtilizator)
        {
            InitializeComponent();

            IdUtilizator = idUtilizator;

            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Mesaje_Load(object sender, EventArgs e)
        {
            listBoxConversatii.Visible = false;

            MonumentBD monumentBD = new MonumentBD();
            conversatii = monumentBD.GetConversatii(IdUtilizator);

            afiseazaListaConversatii(IdUtilizator);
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

        private void afiseazaListaConversatii(int IdUtilizator)
        {
            flowLayoutPanelConversatii.Controls.Clear();
            flowLayoutPanelFereastraMesaje.Controls.Clear();

            flowLayoutPanelFereastraMesaje.Controls.Add(new Label
            {
                Text = "Selectează o conversație pentru a vedea mesajele acesteia.",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true
            });

            if (conversatii.Count == 0)
            {
                Label labelListaConversatiiGoala = new Label();
                labelListaConversatiiGoala.Text = "Nu aveți nicio conversație!";
                labelListaConversatiiGoala.AutoSize = true;
                labelListaConversatiiGoala.Font = new Font("Segoe UI", 16, FontStyle.Italic);
                labelListaConversatiiGoala.ForeColor = Color.Black;
                labelListaConversatiiGoala.Margin = new Padding(10);
                labelListaConversatiiGoala.TextAlign = ContentAlignment.MiddleCenter;

                flowLayoutPanelConversatii.Controls.Add(labelListaConversatiiGoala);
                flowLayoutPanelConversatii.FlowDirection = FlowDirection.TopDown;
                flowLayoutPanelConversatii.WrapContents = false;
                flowLayoutPanelConversatii.AutoScroll = false;
                flowLayoutPanelConversatii.Padding = new Padding(100, 350, 50, 350);

                return;
            }

            foreach (var conv in conversatii)
            {
                Utilizator celalaltUtilizator;
                if (conv.Expeditor.IdUtilizator == IdUtilizator)
                {
                    celalaltUtilizator = conv.Destinatar;
                }
                else
                {
                    celalaltUtilizator = conv.Expeditor;
                }

                MarginiPanel panelConversatie = new MarginiPanel();
                panelConversatie.Width = flowLayoutPanelConversatii.Width - 25;
                panelConversatie.Height = 90; 
                panelConversatie.Margin = new Padding(5);
                panelConversatie.BackColor = Color.FromArgb(128, 138, 122);
                panelConversatie.Tag = conv.IdConversatie;
                panelConversatie.Cursor = Cursors.Hand;
                panelConversatie.Tag = conv.IdConversatie;

                Color culoareInitiala = panelConversatie.BackColor;
                Color culoareMouse = Color.FromArgb(230, 255, 230);

                panelConversatie.MouseEnter += (s, e) => panelConversatie.BackColor = culoareMouse;
                panelConversatie.MouseLeave += (s, e) => panelConversatie.BackColor = culoareInitiala;

                foreach (Control ctrl in panelConversatie.Controls)
                {
                    ctrl.MouseEnter += (s, e) => panelConversatie.BackColor = culoareMouse;
                    ctrl.MouseLeave += (s, e) => panelConversatie.BackColor = culoareInitiala;
                }

                Label labelNumeUtilizator = new Label();
                labelNumeUtilizator.Text = $" {celalaltUtilizator.NumeUtilizator} - {celalaltUtilizator.TipUtilizator.DenumireTipUtilizator}";
                labelNumeUtilizator.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                labelNumeUtilizator.ForeColor = Color.Black;
                labelNumeUtilizator.Location = new Point(10, 10);
                labelNumeUtilizator.AutoSize = true;

                Label labelMonument = new Label();
                labelMonument.Text = conv.Monument != null ? $"Monument: {conv.Monument.DenumireMonument}" : "Conversație generală";
                labelMonument.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                labelMonument.ForeColor = Color.Black;
                labelMonument.Location = new Point(10, 40);
                labelMonument.AutoSize = true;

                configureazaConversatie_Click(panelConversatie, panelConversatie_Click, conv.IdConversatie);

                panelConversatie.Controls.Add(labelNumeUtilizator);
                panelConversatie.Controls.Add(labelMonument);
                flowLayoutPanelConversatii.Controls.Add(panelConversatie);
            }
        }

        private void panelConversatie_Click(object sender, EventArgs e)
        {
            if (sender is Panel panel && panel.Tag is int idConversatie)
            {
                conversatieCurentaID = idConversatie;
                afiseazaMesaje(idConversatie);
            }
        }
        private void configureazaConversatie_Click(Control control, EventHandler handler, int idConversatie)
        {
            control.Click += handler;
            control.Tag = idConversatie;

            foreach (Control child in control.Controls)
            {
                configureazaConversatie_Click(child, handler, idConversatie);
            }
        }

        private void afiseazaMesaje(int idConversatie)
        {
            flowLayoutPanelFereastraMesaje.Controls.Clear();
            flowLayoutPanelFereastraMesaje.AutoScroll = true;
            flowLayoutPanelFereastraMesaje.WrapContents = false;
            flowLayoutPanelFereastraMesaje.FlowDirection = FlowDirection.TopDown;

            var conversatie = conversatii.FirstOrDefault(c => c.IdConversatie == idConversatie);
            if (conversatie != null)
            {
                Utilizator celalat = conversatie.Expeditor.IdUtilizator == UtilizatorLogat.UtilizatorCurent.IdUtilizator
                    ? conversatie.Destinatar
                    : conversatie.Expeditor;

                string numePersoana = $"{celalat.NumeUtilizator}";
                string monument = conversatie.Monument != null ? conversatie.Monument.DenumireMonument : "Conversație necunoscută";

                Label titluConversatie = new Label
                {
                    Text = $"Conversație cu {numePersoana}, {conversatie.Monument.DenumireMonument}",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.Black,
                    AutoSize = true,
                    Margin = new Padding(10)
                };

                flowLayoutPanelFereastraMesaje.Controls.Add(titluConversatie);
            }

            MonumentBD monumentBD = new MonumentBD();
            mesaje = monumentBD.GetMesaje(idConversatie);

            if (!mesaje.Any())
            {
                flowLayoutPanelFereastraMesaje.Controls.Add(new Label
                {
                    Text = "Nu există mesaje în această conversație!",
                    Font = new Font("Segoe UI", 10, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = true
                });
                return;
            }

            foreach (var mesaj in mesaje)
            {
                var panelMesaj = new Panel
                {
                    Width = flowLayoutPanelFereastraMesaje.Width - 25,
                    Margin = new Padding(5, 8, 5, 8),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                };

                var continutMesaj = new TableLayoutPanel
                {
                    ColumnCount = 1,
                    RowCount = 2,
                    Dock = DockStyle.Fill,
                    AutoSize = true
                };

                var labelTilulMesajului = new Label
                {
                    Text = $"{mesaj.Expeditor.NumeUtilizator} • {mesaj.DataTrimitere:dd.MM.yyyy HH:mm}",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = Color.Black,
                    Dock = DockStyle.Top,
                    AutoSize = true
                };

                var labelContinutMesaj = new Label
                {
                    Text = mesaj.ContinutMesaj,
                    Font = new Font("Segoe UI", 12),
                    Dock = DockStyle.Top,
                    Padding = new Padding(15, 3, 5, 5),
                    AutoSize = true
                };

                if (mesaj.Expeditor.IdUtilizator == UtilizatorLogat.UtilizatorCurent.IdUtilizator)
                {
                    Button btnStergeMesaj = new Button
                    {
                        Text = "🗑️",
                        Font = new Font("Segoe UI", 12),
                        BackColor = Color.Transparent,
                        ForeColor = Color.Red,
                        Width = 30, 
                        Height = 30,
                        Dock = DockStyle.Right,
                        Margin = new Padding(0)
                    };
                    btnStergeMesaj.Click += (s, e) =>
                    {
                        if (MessageBox.Show("Ești sigur că vrei să ștergi acest mesaj?", "Confirmare ștergere mesaj", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            monumentBD.StergeMesaj(mesaj.IdMesaj); 
                            afiseazaMesaje(conversatieCurentaID); 
                        }
                    };

                    panelMesaj.Controls.Add(btnStergeMesaj);
                }

                continutMesaj.Controls.Add(labelTilulMesajului, 0, 0);
                continutMesaj.Controls.Add(labelContinutMesaj, 0, 1);

                continutMesaj.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                continutMesaj.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                panelMesaj.Controls.Add(continutMesaj);
                flowLayoutPanelFereastraMesaje.Controls.Add(panelMesaj);
            }

            flowLayoutPanelFereastraMesaje.PerformLayout();
            flowLayoutPanelFereastraMesaje.ScrollControlIntoView(flowLayoutPanelFereastraMesaje.Controls[flowLayoutPanelFereastraMesaje.Controls.Count - 1]);
        }

        private void TrimiteMesaj()
        {
            if (string.IsNullOrWhiteSpace(txtScrieMesaj.Text))
            {
                MessageBox.Show("Trebuie să introduci un mesaj înainte de-al trimite!", "Mesaj gol", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (conversatieCurentaID == -1)
            {
                MessageBox.Show("Trebuie să selectezi o conversație mai întâi!", "Conversație nealeasă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                new MonumentBD().AdaugaMesaj(
                    conversatieCurentaID,
                    UtilizatorLogat.UtilizatorCurent.IdUtilizator,
                    txtScrieMesaj.Text
                );

                afiseazaMesaje(conversatieCurentaID);

                txtScrieMesaj.Clear();
                txtScrieMesaj.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la trimitere: {ex.Message}");
            }
        }

        private void btnTrimiteMesaj_Click(object sender, EventArgs e)
        {
            TrimiteMesaj();
        }

        private void btnStergeConversatie_Click(object sender, EventArgs e)
        {
            if (conversatieCurentaID != -1)
            {
                var confirm = MessageBox.Show("Ești sigur că vrei să ștergi conversația?", "Confirmare ștergere conversație", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    MonumentBD monumentBD = new MonumentBD();
                    monumentBD.StergeConversatie(conversatieCurentaID);

                    listBoxConversatii.Items.Clear();
                    afiseazaListaConversatii(UtilizatorLogat.UtilizatorCurent.IdUtilizator); 
                }
            }
        }

        private void panelFundal_Paint(object sender, PaintEventArgs e)
        {
            Color culoareVerde = Color.FromArgb(128, 138, 122);
            Color culoareCrem = Color.FromArgb(219, 207, 197);

            LinearGradientBrush gradientBrush = new LinearGradientBrush(panelFundal.ClientRectangle, culoareCrem, culoareVerde, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(gradientBrush, panelFundal.ClientRectangle);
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
