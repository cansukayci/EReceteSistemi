namespace EReceteSistemi
{
    abstract class LabTesti
    {
        private int testNo;
        private Hasta hasta;
        private string testAdi;
        private string birim;
        private double sonuc;
        private bool sonucGirildi = false;
        private string notMetni = "";

        protected double normalAlt;
        protected double normalUst;
        protected double kritikAlt;
        protected double kritikUst;

        public int TestNo
        {
            get { return testNo; }
        }

        public Hasta Hasta
        {
            get { return hasta; }
        }

        public string TestAdi
        {
            get { return testAdi; }
        }

        public string Birim
        {
            get { return birim; }
        }

        public double Sonuc
        {
            get { return sonuc; }
        }

        public bool SonucGirildi
        {
            get { return sonucGirildi; }
        }

        public string NotMetni
        {
            get { return notMetni; }
        }

        public string NormalAralik
        {
            get { return normalAlt + " - " + normalUst; }
        }

        public LabTesti(int testNo, Hasta hasta, string testAdi, string birim,
                        double normalAlt, double normalUst, double kritikAlt, double kritikUst)
        {
            this.testNo = testNo;
            this.hasta = hasta;
            this.testAdi = testAdi;
            this.birim = birim;
            this.normalAlt = normalAlt;
            this.normalUst = normalUst;
            this.kritikAlt = kritikAlt;
            this.kritikUst = kritikUst;
        }

        // METHOD OVERLOADING: notsuz ve notlu sonuç girişi
        public void SonucGir(double deger)
        {
            sonuc = deger;
            sonucGirildi = true;
        }

        public void SonucuTemizle()
        {
            sonuc = 0;
            sonucGirildi = false;
            notMetni = "";
           
        }

        public void SonucGir(double deger, string aciklama)
        {
            SonucGir(deger);
            notMetni = aciklama;
        }
        

        public bool KritikMi()
        {
            return sonucGirildi && (sonuc < kritikAlt || sonuc > kritikUst);
        }

        public bool YuksekMi()
        {
            return sonucGirildi && sonuc > normalUst;
        }

        public bool DusukMu()
        {
            return sonucGirildi && sonuc < normalAlt;
        }

        public string Durum()
        {
            if (!sonucGirildi) return "Sonuç bekleniyor";
            if (sonuc < kritikAlt) return "KRİTİK DÜŞÜK";
            if (sonuc > kritikUst) return "KRİTİK YÜKSEK";
            if (sonuc < normalAlt) return "Düşük";
            if (sonuc > normalUst) return "Yüksek";
            return "Normal";
        }

        // Her test kendi yorumunu yazmak ZORUNDA
        public abstract string KlinikYorum();

        // Varsayılan: uyarı yok. İsteyen alt sınıf override eder.
        public virtual string IlacUyarisi(Ilac ilac)
        {
            return "";
        }
    }
}