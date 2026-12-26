using System;
using System.Data.SqlClient;

namespace EReceteSistemi
{
    class Veritabani
    {
        // SUNUCU_ADI yerine SSMS'teki sunucu adını yazın
        private static string baglantiCumlesi =
            "Server=.\\SQLEXPRESS;Database=EReceteDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // ================= PROGRAM AÇILIRKEN YÜKLEME =================

        public static string VerileriYukle(HastaYonetimi hy, LabYonetimi lab, ReceteYonetimi ry, IlacDeposu depo)
        {
            SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                DoktorlariYukle(baglanti, hy);
                HastalariYukle(baglanti, hy);
                TestleriYukle(baglanti, hy, lab);
                ReceteleriYukle(baglanti, hy, ry, depo);
                return "";
            }
            catch (Exception ex)
            {
                return "Veritabanına bağlanılamadı:\r\n" + ex.Message;
            }
            finally
            {
                baglanti.Close();
            }
        }

        private static void DoktorlariYukle(SqlConnection baglanti, HastaYonetimi hy)
        {
            SqlCommand komut = new SqlCommand("SELECT TcNo, Ad, Soyad, Brans, SicilNo, Sifre FROM Doktorlar", baglanti);
            SqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                hy.DoktorEkle(new Doktor(okuyucu.GetString(0), okuyucu.GetString(1), okuyucu.GetString(2),
                    okuyucu.GetString(3), okuyucu.GetString(4), okuyucu.GetString(5)));
            }
            okuyucu.Close();
        }

        private static void HastalariYukle(SqlConnection baglanti, HastaYonetimi hy)
        {
            SqlCommand komut = new SqlCommand("SELECT TcNo, Ad, Soyad, Yas, Alerji FROM Hastalar", baglanti);
            SqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                hy.HastaEkle(new Hasta(okuyucu.GetString(0), okuyucu.GetString(1), okuyucu.GetString(2),
                    okuyucu.GetInt32(3), okuyucu.GetString(4)));
            }
            okuyucu.Close();
        }

        private static void TestleriYukle(SqlConnection baglanti, HastaYonetimi hy, LabYonetimi lab)
        {
            SqlCommand komut = new SqlCommand(
                "SELECT TestNo, HastaTc, Tur, Sonuc, NotMetni FROM LabTestleri ORDER BY TestNo", baglanti);
            SqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                Hasta hasta = hy.HastaAra(okuyucu.GetString(1));
                if (hasta == null)
                {
                    continue;
                }
                LabTesti test = lab.TestYukle(okuyucu.GetInt32(0), hasta, okuyucu.GetInt32(2));
                if (test != null && !okuyucu.IsDBNull(3))
                {
                    string not = okuyucu.GetString(4);
                    if (not == "")
                    {
                        test.SonucGir(okuyucu.GetDouble(3));
                    }
                    else
                    {
                        test.SonucGir(okuyucu.GetDouble(3), not);
                    }
                }
            }
            okuyucu.Close();
        }

        private static void ReceteleriYukle(SqlConnection baglanti, HastaYonetimi hy, ReceteYonetimi ry, IlacDeposu depo)
        {
            SqlCommand komut = new SqlCommand(
                "SELECT r.ReceteNo, r.HastaTc, r.DoktorTc, i.EtkenMadde, i.GunlukDoz " +
                "FROM Receteler r JOIN ReceteIlaclari i ON r.ReceteNo = i.ReceteNo " +
                "ORDER BY r.ReceteNo, i.Id", baglanti);
            SqlDataReader okuyucu = komut.ExecuteReader();
            Recete recete = null;
            while (okuyucu.Read())
            {
                int receteNo = okuyucu.GetInt32(0);
                if (recete == null || recete.ReceteNo != receteNo)
                {
                    Hasta hasta = hy.HastaAra(okuyucu.GetString(1));
                    Doktor doktor = hy.DoktorAra(okuyucu.GetString(2));
                    if (hasta == null || doktor == null)
                    {
                        continue;
                    }
                    recete = new Recete(receteNo, hasta, doktor);
                    ry.ReceteYukle(recete);
                }
                Ilac ilac = depo.IlacBul(okuyucu.GetString(3));
                if (ilac != null)
                {
                    recete.IlacEkle(ilac, okuyucu.GetDouble(4));
                }
            }
            okuyucu.Close();
        }

        // ================= KAYIT / GÜNCELLEME / SİLME =================

        public static string HastaKaydet(Hasta h)
        {
            SqlCommand komut = new SqlCommand(
                "INSERT INTO Hastalar (TcNo, Ad, Soyad, Yas, Alerji) VALUES (@tc, @ad, @soyad, @yas, @alerji)");
            komut.Parameters.AddWithValue("@tc", h.TcNo);
            komut.Parameters.AddWithValue("@ad", h.Ad);
            komut.Parameters.AddWithValue("@soyad", h.Soyad);
            komut.Parameters.AddWithValue("@yas", h.Yas);
            komut.Parameters.AddWithValue("@alerji", h.Alerji);
            return KomutCalistir(komut);
        }

        public static string TestEkle(LabTesti test, int tur)
        {
            SqlCommand komut = new SqlCommand(
                "INSERT INTO LabTestleri (TestNo, HastaTc, Tur, Sonuc, NotMetni) VALUES (@no, @tc, @tur, NULL, '')");
            komut.Parameters.AddWithValue("@no", test.TestNo);
            komut.Parameters.AddWithValue("@tc", test.Hasta.TcNo);
            komut.Parameters.AddWithValue("@tur", tur);
            return KomutCalistir(komut);
        }

        public static string TestGuncelle(LabTesti test)
        {
            SqlCommand komut = new SqlCommand(
                "UPDATE LabTestleri SET Sonuc = @sonuc, NotMetni = @not WHERE TestNo = @no");
            komut.Parameters.AddWithValue("@sonuc", test.Sonuc);
            komut.Parameters.AddWithValue("@not", test.NotMetni);
            komut.Parameters.AddWithValue("@no", test.TestNo);
            return KomutCalistir(komut);
        }

        public static string TestSil(int testNo)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM LabTestleri WHERE TestNo = @no");
            komut.Parameters.AddWithValue("@no", testNo);
            return KomutCalistir(komut);
        }

        public static string ReceteKaydet(Recete recete)
        {
            SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Receteler (ReceteNo, HastaTc, DoktorTc) VALUES (@no, @hasta, @doktor)", baglanti);
                komut.Parameters.AddWithValue("@no", recete.ReceteNo);
                komut.Parameters.AddWithValue("@hasta", recete.Hasta.TcNo);
                komut.Parameters.AddWithValue("@doktor", recete.Doktor.TcNo);
                komut.ExecuteNonQuery();

                for (int i = 0; i < recete.IlacSayisi; i++)
                {
                    SqlCommand ilacKomut = new SqlCommand(
                        "INSERT INTO ReceteIlaclari (ReceteNo, EtkenMadde, GunlukDoz) VALUES (@no, @etken, @doz)", baglanti);
                    ilacKomut.Parameters.AddWithValue("@no", recete.ReceteNo);
                    ilacKomut.Parameters.AddWithValue("@etken", recete.IlacGetir(i).EtkenMadde);
                    ilacKomut.Parameters.AddWithValue("@doz", recete.DozGetir(i));
                    ilacKomut.ExecuteNonQuery();
                }
                return "";
            }
            catch (Exception ex)
            {
                return "Veritabanı hatası: " + ex.Message;
            }
            finally
            {
                baglanti.Close();
            }
        }

        // Tek bir INSERT / UPDATE / DELETE komutunu çalıştırır
        private static string KomutCalistir(SqlCommand komut)
        {
            SqlConnection baglanti = new SqlConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                komut.Connection = baglanti;
                komut.ExecuteNonQuery();
                return "";
            }
            catch (Exception ex)
            {
                return "Veritabanı hatası: " + ex.Message;
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
}