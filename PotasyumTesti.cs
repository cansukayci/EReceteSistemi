namespace EReceteSistemi
{
    class PotasyumTesti : LabTesti
    {
        public PotasyumTesti(int testNo, Hasta hasta)
            : base(testNo, hasta, "Potasyum", "mmol/L", 3.5, 5.1, 2.8, 6.2)
        {
        }

        public override string KlinikYorum()
        {
            if (!SonucGirildi) return "";
            if (Sonuc < kritikAlt) return "Ciddi hipokalemi! Ritim bozukluğu riski, EKG çekilmeli.";
            if (Sonuc > kritikUst) return "Ciddi hiperkalemi! Kalp durması riski, acil tedavi gerekli.";
            if (Sonuc > normalUst) return "Hafif hiperkalemi, potasyum yükselten ilaçlardan kaçının.";
            if (Sonuc < normalAlt) return "Hafif hipokalemi, takviye değerlendirilebilir.";
            return "Potasyum normal sınırlarda.";
        }

        public override string IlacUyarisi(Ilac ilac)
        {
            if (YuksekMi() && ilac.PotasyumYukseltir)
            {
                return "• LAB UYARISI: Potasyum yüksek (" + Sonuc + " mmol/L). " + ilac.Ad + " potasyumu daha da yükseltebilir.\r\n";
            }
            return "";
        }
    }
}