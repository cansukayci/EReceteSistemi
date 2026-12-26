namespace EReceteSistemi
{
    class ReceteYonetimi
    {
        private Recete[] receteler = new Recete[100];
        private int receteSayisi = 0;
        private int sonReceteNo = 1000;

        private KararDestek kararDestek;

        public int ReceteSayisi
        {
            get { return receteSayisi; }
        }

        public ReceteYonetimi(KararDestek kararDestek)
        {
            this.kararDestek = kararDestek;
        }

        public Recete YeniReceteOlustur(Hasta hasta, Doktor doktor)
        {
            sonReceteNo++;
            return new Recete(sonReceteNo, hasta, doktor);
        }

        // sira: 0'dan başlar
        public Recete ReceteGetir(int sira)
        {
            if (sira < 0 || sira >= receteSayisi)
            {
                return null;
            }
            return receteler[sira];
        }

        // Başarılıysa "" döndürür, değilse hata mesajı
        public string ReceteKaydet(Recete recete)
        {
            if (recete.IlacSayisi == 0)
            {
                return "Reçeteye en az bir ilaç eklenmelidir.";
            }
            if (receteSayisi >= receteler.Length)
            {
                return "Reçete kapasitesi dolu.";
            }
            receteler[receteSayisi] = recete;
            receteSayisi++;
            return "";
        }

        // KESİN ENGELLER: varsa ilaç eklenemez
        public string EngelKontrol(Recete recete, Ilac ilac, double doz)
        {
            if (recete.DoluMu)
            {
                return "Bir reçeteye en fazla 10 ilaç yazılabilir.";
            }
            if (recete.IlacVarMi(ilac))
            {
                return "Bu ilaç zaten reçetede var.";
            }
            if (recete.Hasta.AlerjisiVarMi(ilac.EtkenMadde))
            {
                return "ALERJİ! Hastanın " + ilac.EtkenMadde + " alerjisi var. Bu ilaç yazılamaz.";
            }
            if (doz <= 0)
            {
                return "Geçerli bir doz girin.";
            }
            if (doz > ilac.MaxGunlukDoz)
            {
                return "Girilen doz maksimum günlük dozu (" + ilac.MaxGunlukDoz + " mg) aşıyor.";
            }
            return "";
        }

        // UYARILAR: doktor onaylarsa yine de eklenebilir
        public string UyariKontrol(Recete recete, Ilac ilac)
        {
            return recete.EtkilesimKontrolEt(ilac) + kararDestek.LabIlacKontrol(recete.Hasta, ilac);
        }
        // Veritabanından gelen reçeteyi kontrolsüz ekler
        public void ReceteYukle(Recete recete)
        {
            if (receteSayisi < receteler.Length)
            {
                receteler[receteSayisi] = recete;
                receteSayisi++;
            }
            if (recete.ReceteNo > sonReceteNo)
            {
                sonReceteNo = recete.ReceteNo;
            }
        }
    }
}