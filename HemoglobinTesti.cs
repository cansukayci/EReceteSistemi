namespace EReceteSistemi
{
    class HemoglobinTesti : LabTesti
    {
        public HemoglobinTesti(int testNo, Hasta hasta)
            : base(testNo, hasta, "Hemoglobin", "g/dL", 12, 17, 7, 20)
        {
        }

        public override string KlinikYorum()
        {
            if (!SonucGirildi) return "";
            if (Sonuc < kritikAlt) return "Ağır anemi! Kan transfüzyonu değerlendirilmeli.";
            if (Sonuc > kritikUst) return "Çok yüksek hemoglobin! Polisitemi açısından değerlendirilmeli.";
            if (Sonuc < normalAlt) return "Anemi mevcut, kanama ve demir eksikliği araştırılmalı.";
            if (Sonuc > normalUst) return "Hemoglobin hafif yüksek.";
            return "Hemoglobin normal sınırlarda.";
        }

        public override string IlacUyarisi(Ilac ilac)
        {
            if (DusukMu() && ilac.KanamaRiski)
            {
                return "• LAB UYARISI: Hemoglobin düşük (" + Sonuc + " g/dL). " + ilac.Ad + " kanama riskini artırır.\r\n";
            }
            return "";
        }
    }
}