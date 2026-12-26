namespace EReceteSistemi
{
    class HastaYonetimi
    {
        private Hasta[] hastalar = new Hasta[100];
        private int hastaSayisi = 0;
        private Doktor[] doktorlar = new Doktor[20];
        private int doktorSayisi = 0;
        public int HastaSayisi
        {
            get { return hastaSayisi; }
        }
        public int DoktorSayisi
        {
            get { return doktorSayisi; }
        }
        // Başarılıysa "" döndürür, değilse hata mesajı
        public string HastaEkle(Hasta hasta)
        {
            if (hastaSayisi >= hastalar.Length)
            {
                return "Hasta kapasitesi dolu.";
            }
            if (HastaAra(hasta.TcNo) != null)
            {
                return "Bu TC numarasıyla kayıtlı bir hasta zaten var.";
            }
            hastalar[hastaSayisi] = hasta;
            hastaSayisi++;
            return "";
        }
        public bool DoktorEkle(Doktor doktor)
        {
            if (doktorSayisi >= doktorlar.Length)
            {
                return false;
            }
            doktorlar[doktorSayisi] = doktor;
            doktorSayisi++;
            return true;
        }
        public Hasta HastaGetir(int sira)
        {
            if (sira < 0 || sira >= hastaSayisi)
            {
                return null;
            }
            return hastalar[sira];
        }
        public Doktor DoktorGetir(int sira)
        {
            if (sira < 0 || sira >= doktorSayisi)
            {
                return null;
            }
            return doktorlar[sira];
        }
        public Doktor DoktorAra(string tcNo)
        {
            for (int i = 0; i < doktorSayisi; i++)
            {
                if (doktorlar[i].TcNo == tcNo)
                {
                    return doktorlar[i];
                }
            }
            return null;
        }
        public Doktor DoktorGirisYap(string sicilNo, string sifre)
        {
            for (int i = 0; i < doktorSayisi; i++)
            {
                if (doktorlar[i].SicilNo.ToUpper() == sicilNo.ToUpper() &&
                    doktorlar[i].SifreDogruMu(sifre))
                {
                    return doktorlar[i];
                }
            }
            return null;
        }
        // 1) TC ile arama
        public Hasta HastaAra(string tcNo)
        {
            for (int i = 0; i < hastaSayisi; i++)
            {
                if (hastalar[i].TcNo == tcNo)
                {
                    return hastalar[i];
                }
            }
            return null;
        }
        // 2) Ad ve soyad ile arama
        public Hasta HastaAra(string ad, string soyad)
        {
            for (int i = 0; i < hastaSayisi; i++)
            {
                if (hastalar[i].Ad.ToLower() == ad.Trim().ToLower() &&
                    hastalar[i].Soyad.ToLower() == soyad.Trim().ToLower())
                {
                    return hastalar[i];
                }
            }
            return null;
        }
    }
}