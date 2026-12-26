using System;
using System.Windows.Forms;

namespace EReceteSistemi
{
    partial class KararDestekForm : Form
    {
        private HastaYonetimi hastaYonetimi;
        private ReceteYonetimi receteYonetimi;
        private KararDestek kararDestek;

        public KararDestekForm(HastaYonetimi hastaYonetimi, ReceteYonetimi receteYonetimi, KararDestek kararDestek)
        {
            InitializeComponent();
            this.hastaYonetimi = hastaYonetimi;
            this.receteYonetimi = receteYonetimi;
            this.kararDestek = kararDestek;
        }

        private void KararDestekForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < hastaYonetimi.HastaSayisi; i++)
            {
                Hasta h = hastaYonetimi.HastaGetir(i);
                cmbHasta.Items.Add(h.AdSoyad + " - " + h.TcNo);
            }
            txtRapor.Text = "Hasta seçip 'Rapor Oluştur' butonuna basın.";
        }

        private void btnRaporOlustur_Click(object sender, EventArgs e)
        {
            if (cmbHasta.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir hasta seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Hasta hasta = hastaYonetimi.HastaGetir(cmbHasta.SelectedIndex);
            txtRapor.Text = kararDestek.RaporOlustur(hasta, receteYonetimi);
        }
    }
}
