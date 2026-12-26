namespace EReceteSistemi
{
    class KanSekeriTesti : LabTesti
    {
        public KanSekeriTesti(int testNo, Hasta hasta)
            : base(testNo, hasta, "Açlık Kan Şekeri", "mg/dL", 70, 100, 50, 400)
        {
        }

        public override string KlinikYorum()
        {
            if (!SonucGirildi) return "";
            if (Sonuc < kritikAlt) return "Ciddi hipoglisemi! Acil glukoz desteği değerlendirilmeli.";
            if (Sonuc > kritikUst) return "Ciddi hiperglisemi! Acil değerlendirilmeli.";
            if (Sonuc >= 126) return "Diyabet şüphesi, tekrar ölçüm önerilir.";
            if (Sonuc > normalUst) return "Bozulmuş açlık glukozu (prediyabet).";
            if (Sonuc < normalAlt) return "Hafif hipoglisemi.";
            return "Kan şekeri normal sınırlarda.";
        }

        public override string IlacUyarisi(Ilac ilac)
        {
            if (YuksekMi() && ilac.KanSekeriYukseltir)
            {
                return "• LAB UYARISI: Kan şekeri yüksek (" + Sonuc + " mg/dL). " + ilac.Ad + " kan şekerini daha da yükseltebilir.\r\n";
            }
            return "";
        }
    }
}