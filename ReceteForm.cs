using System;
using System.Windows.Forms;

namespace EReceteSistemi
{
    partial class ReceteForm : Form
    {
        private HastaYonetimi hastaYonetimi;
        private IlacDeposu ilacDeposu;
        private ReceteYonetimi receteYonetimi;
        private Recete aktifRecete = null;

        public ReceteForm(HastaYonetimi hastaYonetimi, IlacDeposu ilacDeposu, ReceteYonetimi receteYonetimi)
        {
            InitializeComponent();
            this.hastaYonetimi = hastaYonetimi;
            this.ilacDeposu = ilacDeposu;
            this.receteYonetimi = receteYonetimi;
        }

        private void ReceteForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < hastaYonetimi.HastaSayisi; i++)
            {
                Hasta h = hastaYonetimi.HastaGetir(i);
                cmbHasta.Items.Add(h.AdSoyad + " - " + h.TcNo);
            }
            for (int i = 0; i < hastaYonetimi.DoktorSayisi; i++)
            {
                Doktor d = hastaYonetimi.DoktorGetir(i);
                cmbDoktor.Items.Add("Dr. " + d.AdSoyad + " (" + d.Brans + ")");
            }
            for (int i = 1; i <= ilacDeposu.IlacSayisi; i++)
            {
                cmbIlac.Items.Add(ilacDeposu.IlacGetir(i).BilgiGetir());
            }

            IlacAlanlariniAc(false);
            ReceteleriGoster();
        }

        private void IlacAlanlariniAc(bool acik)
        {
            cmbIlac.Enabled = acik;
            txtDoz.Enabled = acik;
            btnIlacEkle.Enabled = acik;
            lstReceteIlaclari.Enabled = acik;
            btnReceteKaydet.Enabled = acik;

            cmbHasta.Enabled = !acik;
            cmbDoktor.Enabled = !acik;
            btnYeniRecete.Enabled = !acik;
        }

        private void btnYeniRecete_Click(object sender, EventArgs e)
        {
            if (cmbHasta.SelectedIndex < 0)
            {
                HataGoster("Lütfen bir hasta seçin.");
                return;
            }
            if (cmbDoktor.SelectedIndex < 0)
            {
                HataGoster("Lütfen bir doktor seçin.");
                return;
            }

            Hasta hasta = hastaYonetimi.HastaGetir(cmbHasta.SelectedIndex);
            Doktor doktor = hastaYonetimi.DoktorGetir(cmbDoktor.SelectedIndex);
            aktifRecete = receteYonetimi.YeniReceteOlustur(hasta, doktor);

            lstReceteIlaclari.Items.Clear();
            grpRecete.Text = "Reçete No: " + aktifRecete.ReceteNo + " - " + hasta.AdSoyad;
            IlacAlanlariniAc(true);
        }

        private void cmbIlac_SelectedIndexChanged(object sender, EventArgs e)
        {
            Ilac ilac = ilacDeposu.IlacGetir(cmbIlac.SelectedIndex + 1);
            if (ilac != null)
            {
                lblMaxDoz.Text = "Maks: " + ilac.MaxGunlukDoz + " mg/gün";
            }
        }

        private void btnIlacEkle_Click(object sender, EventArgs e)
        {
            if (aktifRecete == null)
            {
                return;
            }
            if (cmbIlac.SelectedIndex < 0)
            {
                HataGoster("Lütfen bir ilaç seçin.");
                return;
            }

            Ilac ilac = ilacDeposu.IlacGetir(cmbIlac.SelectedIndex + 1);
            double doz = Dogrulama.OndalikCevir(txtDoz.Text);

            string engel = receteYonetimi.EngelKontrol(aktifRecete, ilac, doz);
            if (engel != "")
            {
                MessageBox.Show(engel, "İlaç Eklenemez", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string uyari = receteYonetimi.UyariKontrol(aktifRecete, ilac);
            if (uyari != "")
            {
                DialogResult cevap = MessageBox.Show(
                    "Aşağıdaki uyarılar bulundu:\r\n\r\n" + uyari + "\r\nYine de reçeteye eklensin mi?",
                    "DİKKAT - Klinik Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap != DialogResult.Yes)
                {
                    return;
                }
            }

            aktifRecete.IlacEkle(ilac, doz);
            lstReceteIlaclari.Items.Add(ilac.Ad + " - Günlük " + doz + " mg");
            txtDoz.Clear();
        }

        private void btnReceteKaydet_Click(object sender, EventArgs e)
        {
            string sonuc = receteYonetimi.ReceteKaydet(aktifRecete);
            if (sonuc != "")
            {
                HataGoster(sonuc);
                return;
            }
            string dbHata = Veritabani.ReceteKaydet(aktifRecete);
            if (dbHata != "")
            {
                HataGoster(dbHata);
            }

            MessageBox.Show("Reçete kaydedildi. Reçete No: " + aktifRecete.ReceteNo, "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            aktifRecete = null;
            lstReceteIlaclari.Items.Clear();
            grpRecete.Text = "Reçete Yaz";
            IlacAlanlariniAc(false);
            ReceteleriGoster();
        }

        private void ReceteleriGoster()
        {
            if (receteYonetimi.ReceteSayisi == 0)
            {
                txtReceteler.Text = "Henüz kayıtlı reçete yok.";
                return;
            }
            string metin = "";
            for (int i = 0; i < receteYonetimi.ReceteSayisi; i++)
            {
                metin = metin + receteYonetimi.ReceteGetir(i).ReceteMetni() + "\r\n";
            }
            txtReceteler.Text = metin;
        }

        private void HataGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}