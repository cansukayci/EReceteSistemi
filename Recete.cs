namespace EReceteSistemi
{
    class Recete
    {
        private int receteNo;
        private Hasta hasta;
        private Doktor doktor;

        private Ilac[] ilaclar = new Ilac[10];
        private double[] dozlar = new double[10];
        private int ilacSayisi = 0;

        public int ReceteNo
        {
            get { return receteNo; }
        }

        public Hasta Hasta
        {
            get { return hasta; }
        }

        public Doktor Doktor
        {
            get { return doktor; }
        }

        public int IlacSayisi
        {
            get { return ilacSayisi; }
        }

        public bool DoluMu
        {
            get { return ilacSayisi >= ilaclar.Length; }
        }

        public Recete(int receteNo, Hasta hasta, Doktor doktor)
        {
            this.receteNo = receteNo;
            this.hasta = hasta;
            this.doktor = doktor;
        }

        // sira: 0'dan başlar
        public Ilac IlacGetir(int sira)
        {
            if (sira < 0 || sira >= ilacSayisi)
            {
                return null;
            }
            return ilaclar[sira];
        }

        public double DozGetir(int sira)
        {
            if (sira < 0 || sira >= ilacSayisi)
            {
                return 0;
            }
            return dozlar[sira];
        }

        public bool IlacVarMi(Ilac ilac)
        {
            for (int i = 0; i < ilacSayisi; i++)
            {
                if (ilaclar[i].EtkenMadde == ilac.EtkenMadde)
                {
                    return true;
                }
            }
            return false;
        }

        // Yeni ilacın reçetedeki diğer ilaçlarla etkileşimlerini döndürür
        public string EtkilesimKontrolEt(Ilac yeniIlac)
        {
            string uyarilar = "";
            for (int i = 0; i < ilacSayisi; i++)
            {
                string aciklama = yeniIlac.EtkilesimBul(ilaclar[i]);
                if (aciklama != "")
                {
                    uyarilar = uyarilar + "• ETKİLEŞİM (" + yeniIlac.Ad + " + " + ilaclar[i].Ad + "): " + aciklama + "\r\n";
                }
            }
            return uyarilar;
        }

        public bool IlacEkle(Ilac ilac, double gunlukDoz)
        {
            if (DoluMu)
            {
                return false;
            }
            ilaclar[ilacSayisi] = ilac;
            dozlar[ilacSayisi] = gunlukDoz;
            ilacSayisi++;
            return true;
        }

        public string ReceteMetni()
        {
            string metin = "--------------------------------------------\r\n";
            metin = metin + "REÇETE NO: " + receteNo + "\r\n";
            metin = metin + "Hasta : " + hasta.AdSoyad + " (TC: " + hasta.TcNo + ")\r\n";
            metin = metin + "Doktor: Dr. " + doktor.AdSoyad + " - " + doktor.Brans + "\r\n";
            metin = metin + "İlaçlar:\r\n";
            for (int i = 0; i < ilacSayisi; i++)
            {
                metin = metin + "  " + (i + 1) + ". " + ilaclar[i].Ad + " - Günlük " + dozlar[i] + " mg\r\n";
            }
            return metin;
        }
    }
}