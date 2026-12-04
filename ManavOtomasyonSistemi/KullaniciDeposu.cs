using System;
using System.Data;
using System.Security.Cryptography;
using MySql.Data.MySqlClient;

namespace ManavOtomasyonSistemi
{
    public enum GirisSonucu
    {
        Basarili,
        HataliBilgi,
        HesapPasif,
        YetkiYok
    }

    /// <summary>
    /// "kullanicilar" tablosu üzerindeki tüm işlemler.
    /// Sütunlar: kullanici_id, kullanici_adi, ad_soyad, sifre_tuz, sifre_hash,
    ///           rol, aktif, son_giris.
    /// Şifreler tuzlanmış PBKDF2-SHA256 hash'i olarak tutulur
    /// (100.000 iterasyon, 16 bayt tuz, 32 bayt hash, Base64).
    /// Veritabanı hataları MySqlException olarak yukarı iletilir.
    /// </summary>
    public static class KullaniciDeposu
    {
        private const int TuzUzunlugu = 16;
        private const int HashUzunlugu = 32;
        private const int Iterasyon = 100000;

        // ------------------------------------------------------------ Giriş

        /// <summary>
        /// Kullanıcı adı + şifreyi doğrular, ardından aktiflik kontrolü yapar.
        /// Pasif bilgisi yalnızca şifre doğruysa döner (kullanıcı adı tahminine bilgi sızmasın).
        /// </summary>
        public static GirisSonucu GirisYap(string kullaniciAdi, string sifre, out Kullanici kullanici)
        {
            kullanici = null;
            const string sql =
                "SELECT kullanici_id, kullanici_adi, ad_soyad, rol, aktif, sifre_tuz, sifre_hash " +
                "FROM kullanicilar WHERE kullanici_adi = @kullaniciAdi;";

            using (var baglanti = Veritabani.BaglantiAc())
            {
                Kullanici bulunan;
                byte[] tuz, kayitliHash;

                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        if (!okuyucu.Read())
                            return GirisSonucu.HataliBilgi;

                        bulunan = new Kullanici
                        {
                            Id = okuyucu.GetUInt32("kullanici_id"),
                            KullaniciAdi = okuyucu.GetString("kullanici_adi"),
                            AdSoyad = okuyucu.GetString("ad_soyad"),
                            Rol = okuyucu.GetString("rol"),
                            AktifMi = okuyucu.GetBoolean("aktif")
                        };
                        tuz = Convert.FromBase64String(okuyucu.GetString("sifre_tuz"));
                        kayitliHash = Convert.FromBase64String(okuyucu.GetString("sifre_hash"));
                    }
                }

                if (!SabitSurelikEsit(HashHesapla(sifre, tuz), kayitliHash))
                    return GirisSonucu.HataliBilgi;

                if (bulunan.Rol == Roller.Yetkisiz)
                    return GirisSonucu.YetkiYok;

                if (!bulunan.AktifMi)
                    return GirisSonucu.HesapPasif;

                using (var komut = new MySqlCommand(
                    "UPDATE kullanicilar SET son_giris = NOW() WHERE kullanici_id = @id;", baglanti))
                {
                    komut.Parameters.AddWithValue("@id", bulunan.Id);
                    komut.ExecuteNonQuery();
                }

                kullanici = bulunan;
                return GirisSonucu.Basarili;
            }
        }

        // ------------------------------------------------ Kullanıcı yönetimi

        /// <summary>Kullanıcı listesini döner (şifre sütunları hariç).</summary>
        public static DataTable Listele(bool pasifleriDeGoster)
        {
            string sql =
                "SELECT kullanici_id AS `ID`, kullanici_adi AS `Kullanıcı Adı`, " +
                "ad_soyad AS `Ad Soyad`, rol AS `Rol`, " +
                "IF(aktif = 1, 'Aktif', 'Pasif') AS `Durum`, son_giris AS `Son Giriş` " +
                "FROM kullanicilar " +
                (pasifleriDeGoster ? "" : "WHERE aktif = 1 ") +
                "ORDER BY aktif DESC, ad_soyad;";

            using (var baglanti = Veritabani.BaglantiAc())
            using (var adaptor = new MySqlDataAdapter(sql, baglanti))
            {
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        /// <summary>Yeni kullanıcı ekler. Kullanıcı adı zaten varsa false döner.</summary>
        public static bool Ekle(string kullaniciAdi, string adSoyad, string sifre, string rol)
        {
            var (tuz, hash) = SifreHazirla(sifre);
            const string sql =
                "INSERT INTO kullanicilar (kullanici_adi, ad_soyad, sifre_tuz, sifre_hash, rol, aktif) " +
                "VALUES (@kullaniciAdi, @adSoyad, @tuz, @hash, @rol, 1);";

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@adSoyad", adSoyad);
                    komut.Parameters.AddWithValue("@tuz", tuz);
                    komut.Parameters.AddWithValue("@hash", hash);
                    komut.Parameters.AddWithValue("@rol", rol);
                    komut.ExecuteNonQuery();
                }
                return true;
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
            {
                return false;
            }
        }

        /// <summary>
        /// Kullanıcı bilgilerini günceller. yeniSifre boş/null ise şifre değişmez.
        /// Kullanıcı adı başka bir kayıtta varsa false döner.
        /// </summary>
        public static bool Guncelle(uint id, string kullaniciAdi, string adSoyad, string rol, string yeniSifre)
        {
            bool sifreDegisecek = !string.IsNullOrEmpty(yeniSifre);
            string sql =
                "UPDATE kullanicilar SET kullanici_adi = @kullaniciAdi, ad_soyad = @adSoyad, rol = @rol" +
                (sifreDegisecek ? ", sifre_tuz = @tuz, sifre_hash = @hash" : "") +
                " WHERE kullanici_id = @id;";

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@adSoyad", adSoyad);
                    komut.Parameters.AddWithValue("@rol", rol);
                    if (sifreDegisecek)
                    {
                        var (tuz, hash) = SifreHazirla(yeniSifre);
                        komut.Parameters.AddWithValue("@tuz", tuz);
                        komut.Parameters.AddWithValue("@hash", hash);
                    }
                    komut.ExecuteNonQuery();
                }
                return true;
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
            {
                return false;
            }
        }

        /// <summary>Kaydı silmez; aktif sütununu 1 (aktif) veya 0 (pasif) yapar.</summary>
        public static void DurumDegistir(uint id, bool aktif)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "UPDATE kullanicilar SET aktif = @aktif WHERE kullanici_id = @id;", baglanti))
            {
                komut.Parameters.AddWithValue("@aktif", aktif ? 1 : 0);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Kişiyi silmez: rolünü 'Yetkisiz' yapar ve pasife alır. Kayıt ve geçmiş
        /// satışlardaki bağlantısı korunur; yönetici yeniden rol verip aktif yapabilir.
        /// </summary>
        public static void YetkileriSil(uint id)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "UPDATE kullanicilar SET rol = @rol, aktif = 0 WHERE kullanici_id = @id;", baglanti))
            {
                komut.Parameters.AddWithValue("@rol", Roller.Yetkisiz);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Kullanıcıyı tablodan kalıcı olarak siler. Geçmiş satışlar silinmez;
        /// satislar.kullanici_id (ON DELETE SET NULL) boşalır.
        /// </summary>
        public static void Sil(uint id)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "DELETE FROM kullanicilar WHERE kullanici_id = @id;", baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>Verilen kullanıcı dışındaki aktif yönetici sayısı.</summary>
        public static int DigerAktifYoneticiSayisi(uint haricId)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "SELECT COUNT(*) FROM kullanicilar " +
                "WHERE aktif = 1 AND rol IN ('Yönetici', 'Yonetici') AND kullanici_id <> @id;", baglanti))
            {
                komut.Parameters.AddWithValue("@id", haricId);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        // ------------------------------------------------------- Yardımcılar

        private static (string tuz, string hash) SifreHazirla(string sifre)
        {
            var tuz = new byte[TuzUzunlugu];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(tuz);
            return (Convert.ToBase64String(tuz), Convert.ToBase64String(HashHesapla(sifre, tuz)));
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
