namespace EReceteSistemi
{
    abstract class Kisi
    {
        private string tcNo;
        private string ad;
        private string soyad;

        public string TcNo
        {
            get { return tcNo; }
            private set { tcNo = value; }
        }
        public string Ad
        {
            get { return ad; }
            set
            {
                if (value != null && value.Trim() != "")
                {
                    ad = value.Trim();
                }
            }
        }
        public string Soyad
        {
            get { return soyad; }
            set
            {
                if (value != null && value.Trim() != "")
                {
                    soyad = value.Trim();
                }
            }
        }
        public string AdSoyad
        {
            get { return ad + " " + soyad; }
        }
        public Kisi(string tcNo, string ad, string soyad)
        {
            TcNo = tcNo;
            Ad = ad;
            Soyad = soyad;
        }
        public abstract string BilgiGetir();
    }
}