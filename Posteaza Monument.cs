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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MonuCare_Aplicatia
{
    public partial class Posteaza_Monument : Form
    {
        private List<Imagine> listaImaginiMonument = new List<Imagine>();
        private int indexImagineCurenta = 0;

        private List<Label> steluteSituatieActuala;
        private int SituatieActuala = 0;

        private Point ultimaPozitieCursor;

        public Posteaza_Monument()
        {
            InitializeComponent();

            this.AutoSizeMode = AutoSizeMode.GrowOnly;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Posteaza_Monument_Load(object sender, EventArgs e)
        {
            adaugareTagMonument();
            modificareButoane();
            conditieTipUtilizator();
            afisareComboBox();
            adaugaRandCuStele(4);

            checkedListBoxTag.Height = 900;

            txtDescriereMonument.Multiline = true;
            txtDescriereMonument.ScrollBars = ScrollBars.Vertical;
            txtDescriereMonument.Size = new Size(460, 480);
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
                btnMonumente.Visible = true;
            }
        }

        private void afisareComboBox()
        {
            MonumentBD monumentBD = new MonumentBD();
            comboBoxTipMonument.DataSource = monumentBD.GetToateTipurileDeMonument();
            comboBoxTipMonument.DisplayMember = "DenumireTipMonument";
            comboBoxTipMonument.ValueMember = "IdTipMonument";

            comboBoxStrada.DataSource = monumentBD.GetToateStrazile();
            comboBoxStrada.DisplayMember = "DenumireStrada";
            comboBoxStrada.ValueMember = "IdStrada";

            comboBoxLocalitate.DataSource = monumentBD.GetToateLocalitatile();
            comboBoxLocalitate.DisplayMember = "DenumireLocalitate";
            comboBoxLocalitate.ValueMember = "IdLocalitate";

            comboBoxRegiune.DataSource = monumentBD.GetToateRegiunile();
            comboBoxRegiune.DisplayMember = "DenumireRegiune";
            comboBoxRegiune.ValueMember = "IdRegiune";
        }

        private void adaugareTagMonument()
        {
            checkedListBoxTag.Items.Clear();

            MonumentBD monumentBD = new MonumentBD();
            List<Tag> toateTagurile = monumentBD.GetToateTagurile();

            foreach (Tag tag in toateTagurile)
            {
                checkedListBoxTag.Items.Add(tag);
            }
        }

        private List<Label> adaugaRandCuStele(int indexRand)
        {
            List<Label> stelute = new List<Label>();

            FlowLayoutPanel panelStele = new FlowLayoutPanel
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 10, 0, 0)
            };

            for (int i = 0; i < 5; i++)
            {
                int indexStea = i;
                Label stea = new Label
                {
                    Text = "☆",
                    Font = new Font("Segoe UI", 16),
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0),
                    Tag = i + 1
                };

                stea.Click += (s, e) =>
                {
                    if (s is Label clickedLabel && clickedLabel.Tag is int valoareStea)
                    {
                        actualizeazaStelute(stelute, valoareStea, indexRand);
                    }
                };

                stelute.Add(stea);
                panelStele.Controls.Add(stea);
            }

            tableLayoutPanelIntroducereDate.Controls.Add(panelStele, 1, indexRand);
            return stelute;
        }

        private void actualizeazaStelute(List<Label> stelute, int valoareStea, int indexRand)
        {
            if (stelute == null || stelute.Count == 0)
                return;

            for (int i = 0; i < stelute.Count; i++)
            {
                if (stelute[i] == null)
                    continue;

                stelute[i].Text = i < valoareStea ? "★" : "☆";
                stelute[i].ForeColor = i < valoareStea ? Color.Gold : Color.Gray;
            }

            if (indexRand == 4)
                SituatieActuala = valoareStea;
        }

        private void btnPosteaza_Click(object sender, EventArgs e)
        {
            var campuriNecompletate = new List<string>();

            if (string.IsNullOrWhiteSpace(txtDenumireMonument.Text))
                campuriNecompletate.Add("Denumire Monument");
            if (string.IsNullOrWhiteSpace(txtDenumireMonument.Text))
                campuriNecompletate.Add("Descriere Monument");
            if (string.IsNullOrWhiteSpace(txtSuprafata.Text))
                campuriNecompletate.Add("Suprafață");
            if (string.IsNullOrWhiteSpace(comboBoxTipMonument.Text))
                campuriNecompletate.Add("Tipul monumentului");
            if (SituatieActuala == 0)
                campuriNecompletate.Add("Situație actuală");
            if (string.IsNullOrWhiteSpace(comboBoxStrada.Text))
                campuriNecompletate.Add("Stradă");
            if (string.IsNullOrWhiteSpace(txtNumarStrada.Text))
                campuriNecompletate.Add("Număr stradă");
            if (string.IsNullOrWhiteSpace(comboBoxLocalitate.Text))
                campuriNecompletate.Add("Localitate");
            if (string.IsNullOrWhiteSpace(comboBoxRegiune.Text))
                campuriNecompletate.Add("Regiune");
            if(string.IsNullOrWhiteSpace(txtLatitudine.Text))
                campuriNecompletate.Add("Latitudine");
            if(string.IsNullOrWhiteSpace(txtLongitudine.Text))
                campuriNecompletate.Add("Longitudine");

            if(campuriNecompletate.Count > 0)
            {
                string campuri = string.Join("\n - ", campuriNecompletate);
                MessageBox.Show("Te rog să completezi următoarele câmpuri înainte de a posta monumentul:\n - " + campuri , "Câmpuri incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listaImaginiMonument.Count == 0)
            {
                MessageBox.Show("Te rog să încarci cel puțin o imagine pentru monument!", "Lipsă imagine monument", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MonumentBD monumentBD = new MonumentBD();

                var tipMonument = new TipMonument { DenumireTipMonument = comboBoxTipMonument.Text };
                int idTipMonument = monumentBD.GetORCreateTIPMONUMENT(tipMonument.DenumireTipMonument);

                var regiune = new Regiune { DenumireRegiune = comboBoxRegiune.Text };
                int idRegiune = monumentBD.GetORCreateREGIUNE(regiune.DenumireRegiune);

                var localitate = new Localitate { DenumireLocalitate = comboBoxLocalitate.Text };
                int idLocalitate = monumentBD.GetORCreateLOCALITATE(localitate.DenumireLocalitate, idRegiune);

                var strada = new Strada { DenumireStrada = comboBoxStrada.Text };
                int idStrada = monumentBD.GetORCreateSTRADA(strada.DenumireStrada, idLocalitate);

                regiune.IdRegiune = idRegiune;
                localitate.IdLocalitate = idLocalitate;
                strada.IdStrada = idStrada;
                tipMonument.IdTipMonument = idTipMonument;

                Monument monument = new Monument(
                    0,
                    txtDenumireMonument.Text,
                    txtDescriereMonument.Text,
                    float.Parse(txtSuprafata.Text),  
                    tipMonument,
                    SituatieActuala,
                    int.Parse(txtNumarStrada.Text),  
                    strada, 
                    localitate, 
                    regiune,  
                    UtilizatorLogat.UtilizatorCurent,
                    DateTime.Now,
                    double.Parse(txtLatitudine.Text),
                    double.Parse(txtLongitudine.Text),
                    listaImaginiMonument
                );

                monument.Taguri = new List<Tag>();
                foreach (Tag tag in checkedListBoxTag.CheckedItems)
                {
                    monument.Taguri.Add(tag);
                }

                int IdMonumentNou = monumentBD.PosteazaMonument(monument);
                int PotentialTuristic = monumentBD.CalculeazaSiActualizeazaScorTuristic(IdMonumentNou);

                MessageBox.Show("Monumentul a fost postat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

                Monumente proprietat_forms = new Monumente(idUtilizator);
                proprietat_forms.Show();
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("A apărut o eroare la salvarea monumentului: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            var confirmareAnulare = MessageBox.Show("Ești sigur că vrei să anulezi postarea monumentului?", "Confirmare anulare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmareAnulare == DialogResult.Yes)
            { 
                int idUtilizator = UtilizatorLogat.UtilizatorCurent.IdUtilizator;

                Monumente formularProprietati = new Monumente(idUtilizator);
                formularProprietati.Show();
                this.Close(); 
            }
        }

        private void afiseazaImagineCurenta()
        {
            if (listaImaginiMonument.Count == 0)
            {
                pictureBoxMonument.Image = null;
                return;
            }

            if (indexImagineCurenta < 0 || indexImagineCurenta >= listaImaginiMonument.Count)
                return;

            string caleImagine = Path.Combine(Application.StartupPath, listaImaginiMonument[indexImagineCurenta].DenumireFisier);

            if (File.Exists(caleImagine))
            {
                using (var stream = new FileStream(caleImagine, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxMonument.Image?.Dispose();
                    pictureBoxMonument.Image = Image.FromStream(stream).Clone() as Image;
                }
            }
        }

        private void btnIncarcaImagine_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Selectează imagini",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string folderDestinatie = Path.Combine(Application.StartupPath, "Images", "Monumente");
                    if (!Directory.Exists(folderDestinatie))
                        Directory.CreateDirectory(folderDestinatie);

                    foreach (var fisier in openFileDialog.FileNames)
                    {
                        string numeFisier = Path.GetFileName(fisier);
                        string caleDestinatie = Path.Combine(folderDestinatie, numeFisier);

                        int counter = 1;
                        while (File.Exists(caleDestinatie))
                        {
                            string numeFisierFaraExt = Path.GetFileNameWithoutExtension(numeFisier);
                            string extensie = Path.GetExtension(numeFisier);
                            caleDestinatie = Path.Combine(folderDestinatie, $"{numeFisierFaraExt}_{counter}{extensie}");
                            counter++;
                        }

                        File.Copy(fisier, caleDestinatie);

                        string caleRelativa = Path.Combine("Images", "Monumente", Path.GetFileName(caleDestinatie));
                        listaImaginiMonument.Add(new Imagine(0, null, caleRelativa));
                    }

                    if (listaImaginiMonument.Count > 0)
                    {
                        string primaImagineFullPath = Path.Combine(Application.StartupPath, listaImaginiMonument[0].DenumireFisier);

                        if (pictureBoxMonument.Image != null)
                        {
                            pictureBoxMonument.Image.Dispose();
                            pictureBoxMonument.Image = null;
                        }

                        using (var stream = new FileStream(primaImagineFullPath, FileMode.Open, FileAccess.Read))
                        {
                            pictureBoxMonument.Image = Image.FromStream(stream).Clone() as Image;
                        }
                    }

                    MessageBox.Show("Imaginea a fost încărcata cu succes.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la încărcarea imaginilor: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSageataInapoi_Click(object sender, EventArgs e)
        {
            if (listaImaginiMonument.Count == 0) return;

            indexImagineCurenta--;
            if (indexImagineCurenta < 0)
                indexImagineCurenta = listaImaginiMonument.Count - 1;

            afiseazaImagineCurenta();
        }

        private void btnSageataInainte_Click(object sender, EventArgs e)
        {
            if (listaImaginiMonument.Count == 0)
                return;

            indexImagineCurenta++;
            if (indexImagineCurenta >= listaImaginiMonument.Count)
                indexImagineCurenta = 0;

            afiseazaImagineCurenta();
        }

        private void btnStergeImagine_Click(object sender, EventArgs e)
        {
            if (listaImaginiMonument.Count == 0) return;

            var confirmare = MessageBox.Show("Sigur doriți să ștergeți imaginea curentă?", "Confirmare ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmare == DialogResult.Yes)
            {
                try
                {
                    string caleCompleta = Path.Combine(Application.StartupPath, listaImaginiMonument[indexImagineCurenta].DenumireFisier);
                    if (File.Exists(caleCompleta))
                    {
                        File.Delete(caleCompleta);
                    }

                    listaImaginiMonument.RemoveAt(indexImagineCurenta);

                    if (listaImaginiMonument.Count == 0)
                    {
                        pictureBoxMonument.Image = null;
                        btnStergeImagine.Visible = false;
                        return;
                    }

                    if (indexImagineCurenta >= listaImaginiMonument.Count)
                        indexImagineCurenta = listaImaginiMonument.Count - 1;

                    afiseazaImagineCurenta();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la ștergerea imaginii: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void modificareButoane()
        {
            btnIncarcaImagine.FlatStyle = FlatStyle.Flat;
            btnIncarcaImagine.FlatAppearance.BorderSize = 0;

            btnStergeImagine.FlatStyle = FlatStyle.Flat;
            btnStergeImagine.FlatAppearance.BorderSize = 0;

            btnPosteaza.FlatStyle = FlatStyle.Flat;
            btnPosteaza.FlatAppearance.BorderSize = 0;

            btnAnuleaza.FlatStyle = FlatStyle.Flat;
            btnAnuleaza.FlatAppearance.BorderSize = 0;

            btnMinimizare.FlatStyle = FlatStyle.Flat;
            btnMinimizare.BackColor = Color.Transparent;
            btnMinimizare.FlatAppearance.BorderSize = 0;

            btnInchidere.FlatStyle = FlatStyle.Flat;
            btnInchidere.BackColor = Color.Transparent;
            btnInchidere.FlatAppearance.BorderSize = 0;
        }

        private void btnMinimizare_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnInchidere_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Posteaza_Monument_MouseDown(object sender, MouseEventArgs e)
        {
            ultimaPozitieCursor = new Point(e.X, e.Y);
        }

        private void Posteaza_Monument_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - ultimaPozitieCursor.X;
                this.Top += e.Y - ultimaPozitieCursor.Y;
            }
        }
    }
}
