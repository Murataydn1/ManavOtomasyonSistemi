using System;
using System.Data;
using MySql.Data.MySqlClient;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Security;

namespace ManavOtomasyonSistemi.Repositories
{
    /// <summary>
    /// Kasa ve rapor sorguları (satislar, satis_detaylari, urunler, kullanicilar).
    ///
    /// Yetki politikaları burada, veritabanı katmanında uygulanır; ekran ne gönderirse göndersin:
    ///  - RaporGoruntule : rapor sorgularının hepsi için gerekli.
    ///  - TumRaporlar    : yoksa tarih her zaman BUGÜN ve yalnızca s.kullanici_id = kendi ID'si.
    ///  - NetKarGoruntule: yoksa tahmini net kâr hesaplanmaz.
    /// </summary>
    public static class RaporRepository
    {
        /// <summary>Rol kuralına göre gerçekte kullanılacak tarih aralığı.</summary>
        public static void TarihAraligi(DateTime istenenBaslangic, DateTime istenenBitis,
                                        out DateTime baslangic, out DateTime bitis)
        {
            if (Yetki.Var(Politika.TumRaporlar))
            {
                baslangic = istenenBaslangic.Date;
                bitis = istenenBitis.Date;
                if (bitis < baslangic)
                {
                    var gecici = baslangic; baslangic = bitis; bitis = gecici;
                }
            }
            else
            {
                baslangic = bitis = DateTime.Today;
            }
        }

        /// <summary>
        /// Ortak WHERE: tarih aralığı (bitiş günü dahil) + kasiyerse kendi satışları.
        /// "s" takma adlı satislar tablosu için yazılmıştır.
        /// </summary>
        private static string Filtre(MySqlCommand komut, DateTime baslangic, DateTime bitis)
        {
            Yetki.Gerekli(Politika.RaporGoruntule);

            TarihAraligi(baslangic, bitis, out var bas, out var bit);
            komut.Parameters.AddWithValue("@baslangic", bas);
            komut.Parameters.AddWithValue("@bitisSonrasi", bit.AddDays(1));   // < ertesi gün 00:00

            string sql = " WHERE s.satis_tarihi >= @baslangic AND s.satis_tarihi < @bitisSonrasi";
            if (!Yetki.Var(Politika.TumRaporlar))
            {
                sql += " AND s.kullanici_id = @kullaniciId";
                komut.Parameters.AddWithValue("@kullaniciId", Oturum.KullaniciID);
            }
            return sql;
        }

        public static KasaOzeti KasaOzetiGetir(DateTime baslangic, DateTime bitis)
        {
            var ozet = new KasaOzeti();

            using (var baglanti = Veritabani.BaglantiAc())
            {
                // Nakit / Kart toplamları ve fiş sayısı
                using (var komut = new MySqlCommand { Connection = baglanti })
                {
                    komut.CommandText =
                        "SELECT s.odeme_turu, COUNT(*) AS fis, COALESCE(SUM(s.toplam_tutar), 0) AS tutar, " +
                        "       COALESCE(SUM(s.alinan_tutar), 0) AS alinan, COALESCE(SUM(s.para_ustu), 0) AS para_ustu " +
                        "FROM satislar s" + Filtre(komut, baslangic, bitis) +
                        " GROUP BY s.odeme_turu;";

                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            string tur = okuyucu.GetString("odeme_turu");
                            decimal tutar = okuyucu.GetDecimal("tutar");
                            ozet.FisSayisi += Convert.ToInt32(okuyucu["fis"]);
                            ozet.AlinanNakit += okuyucu.GetDecimal("alinan");
                            ozet.VerilenParaUstu += okuyucu.GetDecimal("para_ustu");

                            if (string.Equals(tur, "Kart", StringComparison.OrdinalIgnoreCase))
                                ozet.Kart += tutar;
                            else
                                ozet.Nakit += tutar;
                        }
                    }
                }

                // Tahmini net kâr: yalnızca NetKarGoruntule politikası. Geçmiş alış fiyatı saklanmadığı için
                // ürünün GÜNCEL alış fiyatı kullanılır, bu yüzden "tahmini".
                if (Yetki.Var(Politika.NetKarGoruntule))
                {
                    using (var komut = new MySqlCommand { Connection = baglanti })
                    {
                        komut.CommandText =
                            "SELECT COALESCE(SUM(d.miktar * (d.birim_fiyat - u.alis_fiyati)), 0) " +
                            "FROM satis_detaylari d " +
                            "INNER JOIN satislar s ON s.satis_id = d.satis_id " +
                            "INNER JOIN urunler u ON u.urun_id = d.urun_id" +
                            Filtre(komut, baslangic, bitis) + ";";
                        ozet.TahminiNetKar = Math.Round(Convert.ToDecimal(komut.ExecuteScalar()), 2);
                    }
                }
            }
            return ozet;
        }

        public static DataTable FisleriGetir(DateTime baslangic, DateTime bitis)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand { Connection = baglanti })
            {
                komut.CommandText =
                    "SELECT s.satis_id AS `Fiş No`, s.satis_tarihi AS `Tarih`, " +
                    "       COALESCE(k.ad_soyad, '(silinmiş kullanıcı)') AS `Kasiyer`, " +
                    "       s.odeme_turu AS `Ödeme`, s.toplam_tutar AS `Toplam`, " +
                    "       s.alinan_tutar AS `Alınan`, s.para_ustu AS `Para Üstü` " +
                    "FROM satislar s " +
                    "LEFT JOIN kullanicilar k ON k.kullanici_id = s.kullanici_id" +
                    Filtre(komut, baslangic, bitis) +
                    " ORDER BY s.satis_tarihi DESC;";

                using (var adaptor = new MySqlDataAdapter(komut))
                {
                    var tablo = new DataTable { Locale = Bicim.Tr };
                    adaptor.Fill(tablo);
                    return tablo;
                }
            }
        }

        /// <summary>Fişin kalemleri. Kasiyer yalnızca bugünkü kendi fişinin detayını görebilir.</summary>
        public static DataTable FisDetayiGetir(uint satisId)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand { Connection = baglanti })
            {
                // Aralık burada önemsiz (yönetici için geniş tutulur); kasiyerde Filtre bugüne ve kendine sabitler.
                komut.CommandText =
                    "SELECT u.urun_adi AS `Ürün`, u.birim AS `Birim`, d.miktar AS `Miktar`, " +
                    "       d.birim_fiyat AS `Birim Fiyat`, ROUND(d.miktar * d.birim_fiyat, 2) AS `Tutar` " +
                    "FROM satis_detaylari d " +
                    "INNER JOIN satislar s ON s.satis_id = d.satis_id " +
                    "INNER JOIN urunler u ON u.urun_id = d.urun_id" +
                    Filtre(komut, new DateTime(2000, 1, 1), DateTime.Today.AddYears(100)) +
                    " AND d.satis_id = @satisId ORDER BY d.satis_detay_id;";
                komut.Parameters.AddWithValue("@satisId", satisId);

                using (var adaptor = new MySqlDataAdapter(komut))
                {
                    var tablo = new DataTable { Locale = Bicim.Tr };
                    adaptor.Fill(tablo);
                    return tablo;
                }
            }
        }
    }
}
