using System;
using System.Windows.Forms;

namespace EReceteSistemi
{
    partial class AnaForm : Form
    {
        private HastaYonetimi hastaYonetimi = new HastaYonetimi();
        private LabYonetimi labYonetimi = new LabYonetimi();
        private IlacDeposu ilacDeposu = new IlacDeposu();
        private KararDestek kararDestek;
        private ReceteYonetimi receteYonetimi;

        public AnaForm()
        {
            InitializeComponent();
            kararDestek = new KararDestek(labYonetimi);
            receteYonetimi = new ReceteYonetimi(kararDestek);
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            string hata = Veritabani.VerileriYukle(hastaYonetimi, labYonetimi, receteYonetimi, ilacDeposu);
            if (hata != "")
            {
                MessageBox.Show(hata, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            GirisForm giris = new GirisForm(hastaYonetimi);
            if (giris.ShowDialog() != DialogResult.OK)
            {
                this.Close();
                return;
            }
            Doktor doktor = giris.GirisYapanDoktor;
            this.Text = "E-Reçete Sistemi - Dr. " + doktor.AdSoyad + " (" + doktor.Brans + ")";
        }

        private void btnHasta_Click(object sender, EventArgs e)
        {
            HastaForm form = new HastaForm(hastaYonetimi);
            form.ShowDialog();
        }

        private void btnRecete_Click(object sender, EventArgs e)
        {
            ReceteForm form = new ReceteForm(hastaYonetimi, ilacDeposu, receteYonetimi);
            form.ShowDialog();
        }

        private void btnLab_Click(object sender, EventArgs e)
        {
            LabForm form = new LabForm(hastaYonetimi, labYonetimi);
            form.ShowDialog();
        }

        private void btnKararDestek_Click(object sender, EventArgs e)
        {
            KararDestekForm form = new KararDestekForm(hastaYonetimi, receteYonetimi, kararDestek);
            form.ShowDialog();
        }
    }
}