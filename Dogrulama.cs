namespace EReceteSistemi
{
    class Dogrulama
    {
        public static bool SadeceRakamMi(string metin)
        {
            if (metin.Length == 0)
            {
                return false;
            }
            for (int i = 0; i < metin.Length; i++)
            {
                if (metin[i] < '0' || metin[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

        public static bool TcGecerliMi(string tc)
        {
            return tc.Length == 11 && SadeceRakamMi(tc) && tc[0] != '0';
        }
        // Geçersizse -1 döndürür
        public static int TamSayiCevir(string metin)
        {
            metin = metin.Trim();
            if (!SadeceRakamMi(metin) || metin.Length > 9)
            {
                return -1;
            }
            int sonuc = 0;
            for (int i = 0; i < metin.Length; i++)
            {
                sonuc = sonuc * 10 + (metin[i] - '0');
            }
            return sonuc;
        }
        // 5.2 veya 5,2 kabul edilir. Geçersizse -1 döndürür
        public static double OndalikCevir(string metin)
        {
            metin = metin.Trim();
            double sonuc = 0;
            double carpan = 0.1;
            bool virgulGeldi = false;
            int rakamSayisi = 0;

            for (int i = 0; i < metin.Length; i++)
            {
                char c = metin[i];
                if (c >= '0' && c <= '9')
                {
                    int rakam = c - '0';
                    if (virgulGeldi == false)
                    {
                        sonuc = sonuc * 10 + rakam;
                    }
                    else
                    {
                        sonuc = sonuc + rakam * carpan;
                        carpan = carpan / 10;
                    }
                    rakamSayisi++;
                }
                else if ((c == '.' || c == ',') && virgulGeldi == false)
                {
                    virgulGeldi = true;
                }
                else
                {
                    return -1;
                }
            }

            if (rakamSayisi == 0 || rakamSayisi > 9)
            {
                return -1;
            }
            return sonuc;
        }
    }
}