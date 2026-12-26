using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceteSistemi
{
 
    
        class Hasta : Kisi
        {
            private int yas;
            private string alerji;

            public int Yas
            {
                get { return yas; }
                set
                {
                    if (value >= 0 && value <= 120)
                    {
                        yas = value;
                    }
                }
            }

            public string Alerji
            {
                get { return alerji; }
                set
                {
                    if (value == null || value.Trim() == "")
                    {
                        alerji = "Yok";
                    }
                    else
                    {
                        alerji = value.Trim().ToLower();
                    }
                }
            }

            public Hasta(string tcNo, string ad, string soyad, int yas, string alerji)
                :base(tcNo, ad, soyad)
            {
                Yas = yas;
                Alerji = alerji;
            }

            public bool AlerjisiVarMi(string etkenMadde)
            {
                return alerji == etkenMadde.ToLower();
            }

            public override string BilgiGetir()
            {
                return "[HASTA] TC: " + TcNo + " | " + AdSoyad + " | Yaş: " + Yas + " | Alerji: " + Alerji;
            }
        }
    
}
