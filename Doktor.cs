using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceteSistemi
{
        class Doktor : Kisi
        {
            private string brans;
            private string sicilNo;
        private string sifre = "";

            public string Brans
            {
                get { return brans; }
                set
                {
                    if (value != null && value.Trim() != "")
                    {
                        brans = value.Trim();
                    }
                }
            }

            public string SicilNo
            {
                get { return sicilNo; }
                private set { sicilNo = value; }
            }

            public Doktor(string tcNo, string ad, string soyad, string brans, string sicilNo)
                : base(tcNo, ad, soyad)
            {
                Brans = brans;
                SicilNo = sicilNo;
            }

            public override string BilgiGetir()
            {
                return "[DOKTOR] Dr. " + AdSoyad + " | Branş: " + Brans + " | Sicil: " + SicilNo;
            }
        // CONSTRUCTOR OVERLOADING: şifreli doktor oluşturma
        public Doktor(string tcNo, string ad, string soyad, string brans, string sicilNo, string sifre)
            : base(tcNo, ad, soyad)
        {
            Brans = brans;
            SicilNo = sicilNo;
            this.sifre = sifre;
        }

        // Şifre dışarıya hiç verilmez, sadece doğru mu diye kontrol edilir
        public bool SifreDogruMu(string girilenSifre)
        {
            return sifre != "" && sifre == girilenSifre;
        }
    }
    
}
