using System;
using System.Security.Cryptography;
using MySqlConnector;

namespace ManavOtomasyonSistemi
{
    /// <summary>
    /// Kullanıcı hesaplarını MySQL'deki "kullanicilar" tablosunda saklar.
    /// Şifreler düz metin değil, tuzlanmış PBKDF2-SHA256 hash'i olarak tutulur
    /// (100.000 iterasyon, 16 bayt tuz, 32 bayt hash, Base64).
    /// Veritabanı hataları (sunucu kapalı vb.) MySqlException olarak yukarı iletilir.
    /// </summary>
    public static class KullaniciDeposu
    {
        private const int TuzUzunlugu = 16;
        private const int HashUzunlugu = 32;
        private const int Iterasyon = 100000;

        /// <summary>Yeni kullanıcı ekler (rol: Kasiyer). Kullanıcı adı zaten varsa false döner.</summary>
        public static bool KayitOl(string kullaniciAdi, string adSoyad, string sifre)
        {
            var tuz = new byte[TuzUzunlugu];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(tuz);
            var hash = HashHesapla(sifre, tuz);

            const string sql =
                "INSERT INTO kullanicilar (kullanici_adi, ad_soyad, sifre_tuz, sifre_hash) " +
                "VALUES (@kullaniciAdi, @adSoyad, @tuz, @hash);";

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@adSoyad", adSoyad);
                    komut.Parameters.AddWithValue("@tuz", Convert.ToBase64String(tuz));
                    komut.Parameters.AddWithValue("@hash", Convert.ToBase64String(hash));
                    komut.ExecuteNonQuery();
                }
                return true;
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return false;
            }
        }

        /// <summary>Bilgiler doğru ve hesap aktifse kullanıcıyı, değilse null döner.</summary>
        public static Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            const string sql =
                "SELECT kullanici_id, kullanici_adi, ad_soyad, rol, sifre_tuz, sifre_hash " +
                "FROM kullanicilar WHERE kullanici_adi = @kullaniciAdi AND aktif = 1;";

            using (var baglanti = Veritabani.BaglantiAc())
            {
                Kullanici kullanici;
                byte[] tuz, kayitliHash;

                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        if (!okuyucu.Read())
                            return null;

                        kullanici = new Kullanici
                        {
                            Id = okuyucu.GetUInt32("kullanici_id"),
                            KullaniciAdi = okuyucu.GetString("kullanici_adi"),
                            AdSoyad = okuyucu.GetString("ad_soyad"),
                            Rol = okuyucu.GetString("rol")
                        };
                        tuz = Convert.FromBase64String(okuyucu.GetString("sifre_tuz"));
                        kayitliHash = Convert.FromBase64String(okuyucu.GetString("sifre_hash"));
                    }
                }

                if (!SabitSurelikEsit(HashHesapla(sifre, tuz), kayitliHash))
                    return null;

                using (var komut = new MySqlCommand(
                    "UPDATE kullanicilar SET son_giris = NOW() WHERE kullanici_id = @id;", baglanti))
                {
                    komut.Parameters.AddWithValue("@id", kullanici.Id);
                    komut.ExecuteNonQuery();
                }
                return kullanici;
            }
        }

        private static byte[] HashHesapla(string sifre, byte[] tuz)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, Iterasyon, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(HashUzunlugu);
        }

        private static bool SabitSurelikEsit(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}
