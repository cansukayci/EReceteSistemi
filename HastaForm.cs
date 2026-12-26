using System;
using System.Windows.Forms;

namespace EReceteSistemi
{
    partial class HastaForm : Form
    {
        private HastaYonetimi hastaYonetimi;

        public HastaForm(HastaYonetimi hastaYonetimi)
        {
            InitializeComponent();
            this.hastaYonetimi = hastaYonetimi;
        }
        private void HastaForm_Load(object sender, EventArgs e)
        {
            TablolariDoldur();
        }
        private void TablolariDoldur()
        {
            dgvHastalar.Rows.Clear();
            for (int i = 0; i < hastaYonetimi.HastaSayisi; i++)
            {
                Hasta h = hastaYonetimi.HastaGetir(i);
                dgvHastalar.Rows.Add(h.TcNo, h.AdSoyad, h.Yas, h.Alerji);
            }
            dgvHastalar.ClearSelection();

            dgvDoktorlar.Rows.Clear();
            for (int i = 0; i < hastaYonetimi.DoktorSayisi; i++)
            {
                Doktor d = hastaYonetimi.DoktorGetir(i);
                dgvDoktorlar.Rows.Add("Dr. " + d.AdSoyad, d.Brans, d.SicilNo);
            }
            dgvDoktorlar.ClearSelection();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string tc = txtTc.Text.Trim();
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string alerji = txtAlerji.Text.Trim();
            int yas = Dogrulama.TamSayiCevir(txtYas.Text);

            if (!Dogrulama.TcGecerliMi(tc))
            {
                HataGoster("TC kimlik no 11 haneli olmalı, sadece rakam içermeli ve 0 ile başlamamalı.");
                txtTc.Focus();
                return;
            }
            if (ad == "")
            {
                HataGoster("Ad boş bırakılamaz.");
                txtAd.Focus();
                return;
            }
            if (soyad == "")
            {
                HataGoster("Soyad boş bırakılamaz.");
                txtSoyad.Focus();
                return;
            }
            if (yas < 0 || yas > 120)
            {
                HataGoster("Yaş 0 ile 120 arasında bir tam sayı olmalı.");
                txtYas.Focus();
                return;
            }
            if (alerji == "")
            {
                alerji = "Yok";
            }

            Hasta yeniHasta = new Hasta(tc, ad, soyad, yas, alerji);
            string sonuc = hastaYonetimi.HastaEkle(yeniHasta);
            if (sonuc != "")
            {
                HataGoster(sonuc);
                return;
            }

            string dbHata = Veritabani.HastaKaydet(yeniHasta);
            if (dbHata != "")
            {
                HataGoster(dbHata);
                return;
            }

            MessageBox.Show("Hasta başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtTc.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtYas.Clear();
            txtAlerji.Text = "Yok";
            TablolariDoldur();
        }

        private void btnTcAra_Click(object sender, EventArgs e)
        {
            string tc = txtAraTc.Text.Trim();
            if (!Dogrulama.TcGecerliMi(tc))
            {
                HataGoster("Geçerli bir TC kimlik no girin. Okunan: [" + tc + "]");
                return;
            }
            AramaSonucunuGoster(hastaYonetimi.HastaAra(tc));
        }

        private void btnAdSoyadAra_Click(object sender, EventArgs e)
        {
            if (txtAraAd.Text.Trim() == "" || txtAraSoyad.Text.Trim() == "")
            {
                HataGoster("Ad ve soyad girin.");
                return;
            }
            AramaSonucunuGoster(hastaYonetimi.HastaAra(txtAraAd.Text, txtAraSoyad.Text));
        }

        private void AramaSonucunuGoster(Hasta hasta)
        {
            if (hasta == null)
            {
                MessageBox.Show("Hasta bulunamadı.", "Arama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvHastalar.ClearSelection();
            for (int i = 0; i < dgvHastalar.Rows.Count; i++)
            {
                if (dgvHastalar.Rows[i].Cells[0].Value.ToString() == hasta.TcNo)
                {
                    dgvHastalar.Rows[i].Selected = true;
                }
            }
            MessageBox.Show(hasta.BilgiGetir(), "Hasta Bulundu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HataGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void s(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtAlerji_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpAra_Enter(object sender, EventArgs e)
        {

        }
    }
}