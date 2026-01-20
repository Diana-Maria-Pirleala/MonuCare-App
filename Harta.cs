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
using System.IO;
using Newtonsoft.Json;
using System.Text.Json;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MonuCare_Aplicatia
{
    public partial class Harta : Form
    {
        private Point ultimaPozitieCursor;

        public Harta()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Harta_Load(object sender, EventArgs e)
        {
            incarcaHarta();
            conditieButoaneUtilizator();
            aparentaButoaneMeniu();
            modificareButonInchidere(btnInchidere);
            modificareButonInchidere(btnMinimizare);
        }

        private async void incarcaHarta()
        {
            string caleFisierHarta = "C:\\Users\\Diana\\Desktop\\Etapa II\\MonuCare\\harta.html";
            this.webView21.Source = new Uri(caleFisierHarta);

            webView21.NavigationCompleted += async (s, ev) =>
            {
                MonumentBD monumentBD = new MonumentBD();
                var monumente = await monumentBD.GetMonumenteLatLongPotential();

                if (monumente != null && monumente.Any())
                {
                    string jsonMonumente = System.Text.Json.JsonSerializer.Serialize(monumente);
                    string script = $"adaugaMonumente({jsonMonumente});";
                    await webView21.ExecuteScriptAsync(script);
                }
            };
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

        private void aparentaButoaneMeniu()
        {
            btnBanat.FlatStyle = FlatStyle.Flat;
            btnBanat.FlatAppearance.BorderSize = 0;
            btnBanat.BackColor = Color.White;

            btnBucovina.FlatStyle = FlatStyle.Flat;
            btnBucovina.FlatAppearance.BorderSize = 0;
            btnBucovina.BackColor = Color.White;

            btnCrisana.FlatStyle = FlatStyle.Flat;
            btnCrisana.FlatAppearance.BorderSize = 0;
            btnCrisana.BackColor = Color.White;

            btnDobrogea.FlatStyle = FlatStyle.Flat;
            btnDobrogea.FlatAppearance.BorderSize = 0;
            btnDobrogea.BackColor = Color.White;

            btnMaramures.FlatStyle = FlatStyle.Flat;
            btnMaramures.FlatAppearance.BorderSize = 0;
            btnMaramures.BackColor = Color.White;

            btnMoldova.FlatStyle = FlatStyle.Flat;
            btnMoldova.FlatAppearance.BorderSize = 0;
            btnMoldova.BackColor = Color.White;

            btnMuntenia.FlatStyle = FlatStyle.Flat;
            btnMuntenia.FlatAppearance.BorderSize = 0;
            btnMuntenia.BackColor = Color.White;

            btnTransilvania.FlatStyle = FlatStyle.Flat;
            btnTransilvania.FlatAppearance.BorderSize = 0;
            btnTransilvania.BackColor = Color.White;

            btnOltenia.FlatStyle = FlatStyle.Flat;
            btnOltenia.FlatAppearance.BorderSize = 0;
            btnOltenia.BackColor = Color.White;
        }

        private async Task ZoomPeRegiune(string regiune)
        {
            var coordonate = new Dictionary<string, (double lat, double lon, int zoom)>
            {
                { "Banat", (45.7537, 21.2257, 8) },
                { "Bucovina", (47.6333, 25.3500, 9) },
                { "Crișana", (47.0733, 21.9211, 8) },
                { "Dobrogea", (44.1710, 28.6520, 8) },
                { "Maramureș", (47.6533, 24.0988, 9) },
                { "Moldova", (47.1517, 27.5879, 8) },
                { "Muntenia", (44.9069, 25.4564, 8) },
                { "Transilvania", (46.7712, 23.6236, 7) },
                { "Oltenia", (44.3090, 23.7960, 8) }
            };

            if (coordonate.TryGetValue(regiune, out var info))
            {
                string script = $"zoomPeRegiune({info.lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                                $"{info.lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {info.zoom});";
                await webView21.ExecuteScriptAsync(script);
            }
        }

        private async void btnBanat_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Banat");
        }

        private async void btnBucovina_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Bucovina");
        }

        private async void btnCrisana_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Crișana");
        }

        private async void btnDobrogea_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Dobrogea");
        }

        private async void btnMaramures_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Maramureș");
        }

        private async void btnMoldova_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Moldova");
        }

        private async void btnMuntenia_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Muntenia");
        }

        private async void btnTransilvania_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Transilvania");
        }

        private async void btnOltenia_Click(object sender, EventArgs e)
        {
            await ZoomPeRegiune("Oltenia");
        }

        private void modificareButonInchidere(IconButton iconButton)
        {
            iconButton.FlatStyle = FlatStyle.Flat;
            iconButton.BackColor = Color.Transparent;
            iconButton.FlatAppearance.BorderSize = 0;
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

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panelMeniuStânga_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }

        private void panelMeniuStânga_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }
    }
}
