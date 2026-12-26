namespace EReceteSistemi
{
    class KararDestek
    {
        private LabYonetimi labYonetimi;

        public KararDestek(LabYonetimi labYonetimi)
        {
            this.labYonetimi = labYonetimi;
        }

        // Hastanın lab sonuçlarına göre bu ilaç için uyarı üretir
        public string LabIlacKontrol(Hasta hasta, Ilac ilac)
        {
            string uyarilar = "";
            for (int i = 0; i < labYonetimi.TestSayisi; i++)
            {
                LabTesti test = labYonetimi.TestGetir(i);
                if (test.Hasta.TcNo == hasta.TcNo)
                {
                    uyarilar = uyarilar + test.IlacUyarisi(ilac);
                }
            }
            return uyarilar;
        }
    
    public string RaporOlustur(Hasta hasta, ReceteYonetimi receteYonetimi)
        {
            string r = "========== KLİNİK KARAR DESTEK RAPORU ==========\r\n";
            r = r + hasta.BilgiGetir() + "\r\n\r\n";

            r = r + "--- LABORATUVAR SONUÇLARI ---\r\n";
            int testSayisi = 0;
            int kritikSayisi = 0;
            for (int i = 0; i < labYonetimi.TestSayisi; i++)
            {
                LabTesti test = labYonetimi.TestGetir(i);
                if (test.Hasta.TcNo != hasta.TcNo)
                {
                    continue;
                }
                testSayisi++;
                if (test.SonucGirildi)
                {
                    r = r + test.TestAdi + ": " + test.Sonuc + " " + test.Birim + "  [" + test.Durum() + "]\r\n";
                    r = r + "    Yorum: " + test.KlinikYorum() + "\r\n";
                }
                else
                {
                    r = r + test.TestAdi + ": sonuç bekleniyor\r\n";
                }
                if (test.KritikMi())
                {
                    kritikSayisi++;
                }
            }
            if (testSayisi == 0)
            {
                r = r + "Hastaya ait test yok.\r\n";
            }

            r = r + "\r\n--- KULLANDIĞI İLAÇLAR ---\r\n";
            int ilacSayisi = 0;
            int ilacUyariSayisi = 0;
            for (int k = 0; k < receteYonetimi.ReceteSayisi; k++)
            {
                Recete recete = receteYonetimi.ReceteGetir(k);
                if (recete.Hasta.TcNo != hasta.TcNo)
                {
                    continue;
                }
                for (int j = 0; j < recete.IlacSayisi; j++)
                {
                    Ilac ilac = recete.IlacGetir(j);
                    ilacSayisi++;
                    string uyari = LabIlacKontrol(hasta, ilac);
                    if (uyari != "")
                    {
                        r = r + uyari;
                        ilacUyariSayisi++;
                    }
                    else
                    {
                        r = r + ilac.Ad + ": sorun yok\r\n";
                    }
                }
            }
            if (ilacSayisi == 0)
            {
                r = r + "Hastaya yazılmış ilaç yok.\r\n";
            }

            r = r + "\r\n--- ÖZET ---\r\n";
            if (kritikSayisi > 0)
            {
                r = r + "!!! " + kritikSayisi + " adet KRİTİK laboratuvar değeri var !!!\r\n";
            }
            if (ilacUyariSayisi > 0)
            {
                r = r + ilacUyariSayisi + " ilaç, laboratuvar sonuçlarıyla risk oluşturuyor.\r\n";
            }
            if (kritikSayisi == 0 && ilacUyariSayisi == 0)
            {
                r = r + "Kritik bir durum tespit edilmedi.\r\n";
            }
            return r;
        }
    } 
}