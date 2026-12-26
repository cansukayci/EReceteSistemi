namespace EReceteSistemi
{
    class Ilac
    {
        private string ad;
        private string etkenMadde;
        private double maxGunlukDoz;

        private string[] etkilesenMaddeler = new string[10];
        private string[] etkilesimAciklamalari = new string[10];
        private int etkilesimSayisi = 0;

        private bool potasyumYukseltir;
        private bool kanSekeriYukseltir;
        private bool kanamaRiski;

        public string Ad
        {
            get { return ad; }
        }

        public string EtkenMadde
        {
            get { return etkenMadde; }
        }

        public double MaxGunlukDoz
        {
            get { return maxGunlukDoz; }
        }

        public bool PotasyumYukseltir
        {
            get { return potasyumYukseltir; }
        }

        public bool KanSekeriYukseltir
        {
            get { return kanSekeriYukseltir; }
        }

        public bool KanamaRiski
        {
            get { return kanamaRiski; }
        }

        public Ilac(string ad, string etkenMadde, double maxGunlukDoz,
                    bool potasyumYukseltir, bool kanSekeriYukseltir, bool kanamaRiski)
        {
            this.ad = ad;
            this.etkenMadde = etkenMadde.ToLower();
            this.maxGunlukDoz = maxGunlukDoz;
            this.potasyumYukseltir = potasyumYukseltir;
            this.kanSekeriYukseltir = kanSekeriYukseltir;
            this.kanamaRiski = kanamaRiski;
        }

        public void EtkilesimEkle(string digerEtkenMadde, string aciklama)
        {
            if (etkilesimSayisi < etkilesenMaddeler.Length)
            {
                etkilesenMaddeler[etkilesimSayisi] = digerEtkenMadde.ToLower();
                etkilesimAciklamalari[etkilesimSayisi] = aciklama;
                etkilesimSayisi++;
            }
        }

        // Etkileşim varsa açıklamasını, yoksa "" döndürür
        public string EtkilesimBul(Ilac diger)
        {
            for (int i = 0; i < etkilesimSayisi; i++)
            {
                if (etkilesenMaddeler[i] == diger.EtkenMadde)
                {
                    return etkilesimAciklamalari[i];
                }
            }
            return "";
        }

        public string BilgiGetir()
        {
            return ad + " (" + etkenMadde + ")";
        }
    }
}