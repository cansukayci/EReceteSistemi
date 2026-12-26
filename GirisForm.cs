using System;
using System.Windows.Forms;

namespace EReceteSistemi
{
    partial class GirisForm : Form
    {
        private HastaYonetimi hastaYonetimi;
        private int hataliDeneme = 0;
        private Doktor girisYapanDoktor = null;

        public Doktor GirisYapanDoktor
        {
            get { return girisYapanDoktor; }
        }

        public GirisForm(HastaYonetimi hastaYonetimi)
        {
            InitializeComponent();
            this.hastaYonetimi = hastaYonetimi;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string sicilNo = txtSicilNo.Text.Trim();
            string sifre = txtSifre.Text;

            if (sicilNo == "" || sifre == "")
            {
                MessageBox.Show("Sicil no ve şifre boş bırakılamaz.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Doktor doktor = hastaYonetimi.DoktorGirisYap(sicilNo, sifre);
            if (doktor == null)
            {
                hataliDeneme++;
                if (hataliDeneme >= 3)
                {
                    MessageBox.Show("3 kez hatalı giriş yapıldı. Program kapatılıyor.", "Giriş Engellendi",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    this.DialogResult = DialogResult.Cancel;
                    return;
                }
                MessageBox.Show("Sicil no veya şifre hatalı.\r\nKalan deneme hakkı: " + (3 - hataliDeneme),
                    "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Clear();
                txtSifre.Focus();
                return;
            }

            girisYapanDoktor = doktor;
            this.DialogResult = DialogResult.OK;
        }
    }
}