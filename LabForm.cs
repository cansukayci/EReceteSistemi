using System;
using System.Drawing;
using System.Windows.Forms;

namespace EReceteSistemi
{
    partial class LabForm : Form
    {
        private HastaYonetimi hastaYonetimi;
        private LabYonetimi labYonetimi;
        private bool sadeceKritikler = false;

        public LabForm(HastaYonetimi hastaYonetimi, LabYonetimi labYonetimi)
        {
            InitializeComponent();
            this.hastaYonetimi = hastaYonetimi;
            this.labYonetimi = labYonetimi;
        }

        private void LabForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < hastaYonetimi.HastaSayisi; i++)
            {
                Hasta h = hastaYonetimi.HastaGetir(i);
                cmbHasta.Items.Add(h.AdSoyad + " - " + h.TcNo);
            }
            cmbTestTuru.SelectedIndex = 0;
            TabloyuDoldur();
        }

        private void TabloyuDoldur()
        {
            dgvTestler.Rows.Clear();
            for (int i = 0; i < labYonetimi.TestSayisi; i++)
            {
                LabTesti test = labYonetimi.TestGetir(i);
                if (sadeceKritikler && !test.KritikMi())
                {
                    continue;
                }

                string sonucMetni = "-";
                if (test.SonucGirildi)
                {
                    sonucMetni = test.Sonuc.ToString();
                }

                int satir = dgvTestler.Rows.Add(test.TestNo, test.Hasta.AdSoyad, test.TestAdi,
                    sonucMetni, test.Birim, test.NormalAralik, test.Durum());

                if (test.KritikMi())
                {
                    dgvTestler.Rows[satir].DefaultCellStyle.BackColor = Color.FromArgb(255, 140, 140);
                    dgvTestler.Rows[satir].DefaultCellStyle.Font = new Font(dgvTestler.Font, FontStyle.Bold);
                }
                else if (test.YuksekMi() || test.DusukMu())
                {
                    dgvTestler.Rows[satir].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 150);
                }
            }
            dgvTestler.ClearSelection();
        }

        private LabTesti SeciliTest()
        {
            if (dgvTestler.SelectedRows.Count == 0)
            {
                return null;
            }
            int testNo = Convert.ToInt32(dgvTestler.SelectedRows[0].Cells[0].Value);
            return labYonetimi.TestBul(testNo);
        }

        private void dgvTestler_SelectionChanged(object sender, EventArgs e)
        {
            LabTesti test = SeciliTest();
            if (test == null)
            {
                lblSeciliTest.Text = "Sağdaki tablodan bir test seçin.";
                return;
            }
            lblSeciliTest.Text = "Seçili: #" + test.TestNo + " " + test.Hasta.AdSoyad + "\r\n" + test.TestAdi;
            if (test.SonucGirildi)
            {
                lblSeciliTest.Text = lblSeciliTest.Text + " (sonuç girilmiş)";
            }
        }

        private void btnTestIste_Click(object sender, EventArgs e)
        {
            if (cmbHasta.SelectedIndex < 0)
            {
                HataGoster("Lütfen bir hasta seçin.");
                return;
            }
            Hasta hasta = hastaYonetimi.HastaGetir(cmbHasta.SelectedIndex);
            int tur = cmbTestTuru.SelectedIndex + 1;

            LabTesti test = labYonetimi.TestIste(hasta, tur);
            if (test == null)
            {
                HataGoster("Test oluşturulamadı.");
                return;
            }

            MessageBox.Show("Test istendi. Test No: " + test.TestNo, "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            TabloyuDoldur();
        }

        private void btnSonucKaydet_Click(object sender, EventArgs e)
        {
            LabTesti test = SeciliTest();
            if (test == null)
            {
                HataGoster("Önce sağdaki tablodan bir test seçin.");
                return;
            }
            if (test.SonucGirildi)
            {
               DialogResult cevap = MessageBox.Show (
                   "Bu testin sonucu zaten girilmiş (" + test.Sonuc + " " + test.Birim + ").\r\nYeni değerle değiştirmek istiyor musunuz?",
                   "Sonucu Düzelt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                {
                    return;
                }
            }

            double deger = Dogrulama.OndalikCevir(txtSonuc.Text);
            if (deger < 0 || deger > 1000)
            {
                HataGoster("Geçerli bir sonuç değeri girin (örn: 5.4).");
                txtSonuc.Focus();
                return;
            }
            test.SonucuTemizle();
            string aciklama = txtNot.Text.Trim();
            if (aciklama == "")
            {
                test.SonucGir(deger);
            }
            else
            {
                test.SonucGir(deger, aciklama);
            }
            string dbHata = Veritabani.TestGuncelle(test);
            if (dbHata != "")
            {
                HataGoster(dbHata);
            }

            txtSonuc.Clear();
            txtNot.Clear();
            TabloyuDoldur();

            if (test.KritikMi())
            {
                MessageBox.Show(
                    "KRİTİK DEĞER UYARISI!\r\n\r\n" +
                    "Hasta: " + test.Hasta.AdSoyad + "\r\n" +
                    "Test: " + test.TestAdi + "\r\n" +
                    "Sonuç: " + test.Sonuc + " " + test.Birim + "  [" + test.Durum() + "]\r\n\r\n" +
                    test.KlinikYorum() + "\r\n\r\n" +
                    "Sorumlu doktora DERHAL bildirilmelidir!",
                    "KRİTİK DEĞER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Sonuç kaydedildi.\r\nDurum: " + test.Durum() + "\r\n" + test.KlinikYorum(),
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTumTestler_Click(object sender, EventArgs e)
        {
            sadeceKritikler = false;
            TabloyuDoldur();
        }

        private void btnKritikler_Click(object sender, EventArgs e)
        {
            sadeceKritikler = true;
            TabloyuDoldur();
        }
        private void btnTestSil_Click(object sender, EventArgs e)
        {
            LabTesti test = SeciliTest();
            if (test == null)
            {
                HataGoster("Önce sağdaki tablodan silinecek testi seçin.");
                return;
            }
            DialogResult cevap = MessageBox.Show(
                "#" + test.TestNo + " " + test.Hasta.AdSoyad + " - " + test.TestAdi + "/r/nBu test silinsin mi?",
                "Test Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes)
            {
                return;
            }
            labYonetimi.TestSil(test.TestNo);
            string dbHata = Veritabani.TestSil(test.TestNo);
            if (dbHata != "")
            {
                HataGoster(dbHata);
            }
            TabloyuDoldur();
            MessageBox.Show("Test silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HataGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}