namespace EReceteSistemi
{
    class IlacDeposu
    {
        private Ilac[] ilaclar = new Ilac[30];
        private int ilacSayisi = 0;

        public int IlacSayisi
        {
            get { return ilacSayisi; }
        }

        public IlacDeposu()
        {
            // ad, etken madde, maks doz, potasyum, kan şekeri, kanama
            Ilac varfarin = new Ilac("Varfarin 5mg", "varfarin", 10, false, false, true);
            Ilac aspirin = new Ilac("Aspirin 100mg", "asetilsalisilik asit", 3000, false, false, true);
            Ilac ibuprofen = new Ilac("Ibuprofen 400mg", "ibuprofen", 2400, false, false, true);
            Ilac parasetamol = new Ilac("Parasetamol 500mg", "parasetamol", 4000, false, false, false);
            Ilac spironolakton = new Ilac("Spironolakton 25mg", "spironolakton", 400, true, false, false);
            Ilac ramipril = new Ilac("Ramipril 5mg", "ramipril", 10, true, false, false);
            Ilac metformin = new Ilac("Metformin 1000mg", "metformin", 2550, false, false, false);
            Ilac prednizolon = new Ilac("Prednizolon 5mg", "prednizolon", 60, false, true, false);
            Ilac klaritromisin = new Ilac("Klaritromisin 500mg", "klaritromisin", 1000, false, false, false);
            Ilac simvastatin = new Ilac("Simvastatin 20mg", "simvastatin", 40, false, false, false);
            Ilac amoksisilin = new Ilac("Amoksisilin 1000mg", "amoksisilin", 3000, false, false, false);

            EtkilesimTanimla(varfarin, aspirin, "Birlikte kullanımda ciddi kanama riski artar.");
            EtkilesimTanimla(varfarin, ibuprofen, "Birlikte kullanımda kanama riski artar.");
            EtkilesimTanimla(varfarin, klaritromisin, "Varfarinin etkisi artar, INR yükselebilir.");
            EtkilesimTanimla(aspirin, ibuprofen, "Mide kanaması riski artar.");
            EtkilesimTanimla(spironolakton, ramipril, "Hiperkalemi (yüksek potasyum) riski.");
            EtkilesimTanimla(ibuprofen, ramipril, "Böbrek fonksiyonu bozulabilir, tansiyon ilacının etkisi azalır.");
            EtkilesimTanimla(simvastatin, klaritromisin, "Kas hasarı (miyopati) riski artar.");
            EtkilesimTanimla(metformin, prednizolon, "Prednizolon kan şekerini yükseltir, metforminin etkisi azalır.");

            IlacEkle(varfarin);
            IlacEkle(aspirin);
            IlacEkle(ibuprofen);
            IlacEkle(parasetamol);
            IlacEkle(spironolakton);
            IlacEkle(ramipril);
            IlacEkle(metformin);
            IlacEkle(prednizolon);
            IlacEkle(klaritromisin);
            IlacEkle(simvastatin);
            IlacEkle(amoksisilin);
        }

        private void IlacEkle(Ilac ilac)
        {
            if (ilacSayisi < ilaclar.Length)
            {
                ilaclar[ilacSayisi] = ilac;
                ilacSayisi++;
            }
        }

        // Etkileşimi iki ilaca da ekler
        private void EtkilesimTanimla(Ilac a, Ilac b, string aciklama)
        {
            a.EtkilesimEkle(b.EtkenMadde, aciklama);
            b.EtkilesimEkle(a.EtkenMadde, aciklama);
        }

        // sira: 1'den başlar
        public Ilac IlacGetir(int sira)
        {
            if (sira < 1 || sira > ilacSayisi)
            {
                return null;
            }
            return ilaclar[sira - 1];
        }
        public Ilac IlacBul(string etkenMadde)
        {
            for (int i = 0; i < ilacSayisi; i++)
            {
                if (ilaclar[i].EtkenMadde == etkenMadde.ToLower())
                {
                    return ilaclar[i];
                }
            }
            return null;
        }
    }
}