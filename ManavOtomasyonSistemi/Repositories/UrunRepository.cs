using System;
using System.Data;
using MySql.Data.MySqlClient;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi.Repositories
{
    /// <summary>
    /// Ürün ve stok yönetimi: urunler (+ kategoriler) tablosu.
    /// Sütunlar: urun_id, urun_adi, kategori_id, birim, alis_fiyati, satis_fiyati, stok.
    /// </summary>
    public static class UrunRepository
    {
        public static readonly string[] Birimler = { "kg", "adet", "demet" };

        /// <summary>Ürün güncelleme / silme yalnızca yöneticiye açık.</summary>
        private static void YoneticiGerekli()
        {
            if (!Oturum.YoneticiMi)
                throw new UnauthorizedAccessException("Bu işlem için yönetici yetkisi gerekir.");
        }

        private static void StokYetkisiGerekli()
        {
            if (!Oturum.UrunYonetimiAcabilir)
                throw new UnauthorizedAccessException("Stok girişi için yetkiniz yok.");
        }

        /// <summary>Ürünleri kategori adıyla birlikte (JOIN) listeler.</summary>
        public static DataTable Listele()
        {
            const string sql =
                "SELECT u.urun_id      AS `Ürün ID`, " +
                "       u.urun_adi     AS `Ürün Adı`, " +
                "       k.kategori_adi AS `Kategori`, " +
                "       u.birim        AS `Birim`, " +
                "       u.alis_fiyati  AS `Alış Fiyatı`, " +
                "       u.satis_fiyati AS `Satış Fiyatı`, " +
                "       u.stok         AS `Mevcut Stok`, " +
                "       u.kategori_id  AS `kategori_id`, " +
                "       u.gorsel       AS `gorsel` " +
                "FROM urunler u " +
                "INNER JOIN kategoriler k ON k.kategori_id = u.kategori_id " +
                "ORDER BY u.urun_adi;";

            using (var baglanti = Veritabani.BaglantiAc())
            using (var adaptor = new MySqlDataAdapter(sql, baglanti))
            {
                var tablo = new DataTable { Locale = Bicim.Tr };
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        /// <summary>Yeni ürün ekler (Yönetici veya Personel; Personel'de fiyatlar 0). Aynı isimde ürün varsa false döner.</summary>
        public static bool Ekle(string urunAdi, uint kategoriId, string birim,
                                decimal alisFiyati, decimal satisFiyati, decimal stok, string gorsel = null)
        {
            // Personel de yeni ürün ekleyebilir ama fiyat giremez: ürün 0 fiyatla
            // "Fiyat bekliyor" olarak kaydedilir ve yönetici fiyatı girene kadar satılamaz.
            StokYetkisiGerekli();
            if (!Oturum.YoneticiMi)
            {
                alisFiyati = 0;
                satisFiyati = 0;
            }
            const string sql =
                "INSERT INTO urunler (urun_adi, kategori_id, birim, alis_fiyati, satis_fiyati, stok, gorsel) " +
                "VALUES (@ad, @kategoriId, @birim, @alis, @satis, @stok, @gorsel);";
            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", urunAdi);
                    komut.Parameters.AddWithValue("@kategoriId", kategoriId);
                    komut.Parameters.AddWithValue("@birim", birim);
                    komut.Parameters.AddWithValue("@alis", alisFiyati);
                    komut.Parameters.AddWithValue("@satis", satisFiyati);
                    komut.Parameters.AddWithValue("@stok", stok);
                    komut.Parameters.AddWithValue("@gorsel", (object)gorsel ?? DBNull.Value);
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
        /// Ürün bilgilerini ve fiyatları günceller (stok burada değişmez; StokEkle kullanılır).
        /// Ad başka bir üründe varsa false döner.
        /// </summary>
        public static bool Guncelle(uint urunId, string urunAdi, uint kategoriId, string birim,
                                    decimal alisFiyati, decimal satisFiyati, string gorsel)
        {
            YoneticiGerekli();
            const string sql =
                "UPDATE urunler SET urun_adi = @ad, kategori_id = @kategoriId, birim = @birim, " +
                "alis_fiyati = @alis, satis_fiyati = @satis, gorsel = @gorsel WHERE urun_id = @id;";
            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", urunId);
                    komut.Parameters.AddWithValue("@ad", urunAdi);
                    komut.Parameters.AddWithValue("@kategoriId", kategoriId);
                    komut.Parameters.AddWithValue("@birim", birim);
                    komut.Parameters.AddWithValue("@alis", alisFiyati);
                    komut.Parameters.AddWithValue("@satis", satisFiyati);
                    komut.Parameters.AddWithValue("@gorsel", (object)gorsel ?? DBNull.Value);
                    komut.ExecuteNonQuery();
                }
                return true;
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
            {
                return false;
            }
        }

        /// <summary>Ürünün kayıtlı görsel dosya adı (yoksa null).</summary>
        public static string GorselGetir(uint urunId)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand("SELECT gorsel FROM urunler WHERE urun_id = @id;", baglanti))
            {
                komut.Parameters.AddWithValue("@id", urunId);
                return komut.ExecuteScalar() as string;
            }
        }

        /// <summary>Gelen malı mevcut stoğun üzerine ekler (stok = stok + miktar).</summary>
        public static void StokEkle(uint urunId, decimal miktar)
        {
            StokYetkisiGerekli();
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "UPDATE urunler SET stok = stok + @miktar WHERE urun_id = @id;", baglanti))
            {
                komut.Parameters.AddWithValue("@miktar", miktar);
                komut.Parameters.AddWithValue("@id", urunId);
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>Ürün satılmışsa (satis_detaylari'nda kaydı varsa) silmez.</summary>
        public static UrunSilSonucu Sil(uint urunId, out int satisSayisi)
        {
            YoneticiGerekli();
            using (var baglanti = Veritabani.BaglantiAc())
            {
                using (var komut = new MySqlCommand(
                    "SELECT COUNT(*) FROM satis_detaylari WHERE urun_id = @id;", baglanti))
                {
                    komut.Parameters.AddWithValue("@id", urunId);
                    satisSayisi = Convert.ToInt32(komut.ExecuteScalar());
                }
                if (satisSayisi > 0)
                    return UrunSilSonucu.SatisKaydiVar;

                try
                {
                    using (var komut = new MySqlCommand(
                        "DELETE FROM urunler WHERE urun_id = @id;", baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", urunId);
                        return komut.ExecuteNonQuery() > 0 ? UrunSilSonucu.Silindi : UrunSilSonucu.Bulunamadi;
                    }
                }
                catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.RowIsReferenced2 ||
                                                ex.Number == (int)MySqlErrorCode.RowIsReferenced)
                {
                    // Kontrol ile silme arasında başka kasada satış yapıldıysa
                    return UrunSilSonucu.SatisKaydiVar;
                }
            }
        }
    }
}
