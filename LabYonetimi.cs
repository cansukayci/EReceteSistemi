using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

namespace EReceteSistemi
{
    class LabYonetimi
    {
        private LabTesti[] testler = new LabTesti[300];
        private int testSayisi = 0;
        private int sonTestNo = 0;

        public int TestSayisi
        {
            get { return testSayisi; }
        }

        // sira: 0'dan başlar
        public LabTesti TestGetir(int sira)
        {
            if (sira < 0 || sira >= testSayisi)
            {
                return null;
            }
            return testler[sira];
        }

        // tur: 1 = Kan Şekeri, 2 = Potasyum, 3 = Hemoglobin
        public LabTesti TestIste(Hasta hasta, int tur)
        {
            if (testSayisi >= testler.Length)
            {
                return null;
            }

            LabTesti test = null;

            switch (tur)
            {
                case 1:
                    test = new KanSekeriTesti(sonTestNo + 1, hasta);
                    break;
                case 2:
                    test = new PotasyumTesti(sonTestNo + 1, hasta);
                    break;
                case 3:
                    test = new HemoglobinTesti(sonTestNo + 1, hasta);
                    break;
                default:
                    return null;
            }

            sonTestNo++;
            testler[testSayisi] = test;
            testSayisi++;
            return test;
        }

        public LabTesti TestBul(int testNo)
        {
            for (int i = 0; i < testSayisi; i++)
            {
                if (testler[i].TestNo == testNo)
                {
                    return testler[i];
                }
            }
            return null;
        
        }
        public bool TestSil(int testNo)
        {
            for (int i = 0; i < testSayisi; i++)
            {
                if (testler[i].TestNo == testNo)
                {
                    for (int j = 1; j < testSayisi - 1; j++)
                        testler[j] = testler[j + 1];
                }
                testler[testSayisi - 1] = null;
                testSayisi--;
                return true;
            }
            return false;
        }
        // Veritabanından gelen testi kendi numarasıyla ekler
        public LabTesti TestYukle(int testNo, Hasta hasta, int tur)
        {
            if (testSayisi >= testler.Length)
            {
                return null;
            }
            LabTesti test = null;
            switch (tur)
            {
                case 1:
                    test = new KanSekeriTesti(testNo, hasta);
                    break;
                case 2:
                    test = new PotasyumTesti(testNo, hasta);
                    break;
                case 3:
                    test = new HemoglobinTesti(testNo, hasta);
                    break;
                default:
                    return null;
            }
            testler[testSayisi] = test;
            testSayisi++;
            if (testNo > sonTestNo)
            {
                sonTestNo = testNo;
            }
            return test;
        }
    }
        }
