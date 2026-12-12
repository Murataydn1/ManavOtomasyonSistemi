using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi.Repositories
{
    /// <summary>
    /// Satış ekranının veritabanı işlemleri:
    /// kategoriler, urunler, satislar, satis_detaylari tabloları.
    /// </summary>
    public static class SatisRepository
    {
        public static List<Kategori> KategorileriGetir()
        {
            var liste = new List<Kategori>();
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "SELECT kategori_id, kategori_adi FROM kategoriler ORDER BY kategori_id;", baglanti))
            using (var okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    liste.Add(new Kategori
                    {
                        Id = okuyucu.GetUInt32("kategori_id"),
                        Ad = okuyucu.GetString("kategori_adi")
                    });
                }
            }
            return liste;
        }

        /// <summary>
        /// Satışa açık ürünler. Satış fiyatı 0 olanlar (personelin eklediği,
        /// yöneticinin henüz fiyat girmediği ürünler) listelenmez.
        /// </summary>
        public static List<Urun> UrunleriGetir()
        {
            var liste = new List<Urun>();
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = new MySqlCommand(
                "SELECT urun_id, urun_adi, kategori_id, birim, satis_fiyati, stok, gorsel " +
                "FROM urunler WHERE satis_fiyati > 0 ORDER BY urun_adi;", baglanti))
            using (var okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    liste.Add(new Urun
                    {
                        Id = okuyucu.GetUInt32("urun_id"),
                        Ad = okuyucu.GetString("urun_adi"),
                        KategoriId = okuyucu.GetUInt32("kategori_id"),
                        Birim = okuyucu.GetString("birim"),
                        SatisFiyati = okuyucu.GetDecimal("satis_fiyati"),
                        Stok = okuyucu.GetDecimal("stok"),
                        Gorsel = okuyucu.IsDBNull(okuyucu.GetOrdinal("gorsel")) ? null : okuyucu.GetString("gorsel")
                    });
                }
            }
            return liste;
        }

        /// <summary>
        /// Satışı tek transaction içinde kaydeder:
        ///  0) Ürün satırlarını kilitleyip (FOR UPDATE) stok kontrolü yapar,
        ///  a) satislar'a fişi ekler,
        ///  b) LAST_INSERT_ID() ile satis_id'yi alıp kalemleri satis_detaylari'na yazar,
        ///  c) urunler.stok'u satılan miktar kadar düşer.
        /// Herhangi bir hata olursa hiçbir değişiklik kalmaz (rollback).
        /// Stok yetmezse StokYetersizException fırlatır. Yeni satis_id'yi döner.
        /// alinanTutar / paraUstu yalnızca nakit satışta verilir; kartta NULL yazılır.
        /// </summary>
        public static uint SatisKaydet(IList<SepetKalemi> kalemler, string odemeTuru,
                                       decimal? alinanTutar = null, decimal? paraUstu = null)
        {
            if (kalemler == null || kalemler.Count == 0)
                throw new ArgumentException("Sepet boş.", nameof(kalemler));

            decimal toplamTutar = kalemler.Sum(k => k.AraToplam);

            using (var baglanti = Veritabani.BaglantiAc())
            using (var islem = baglanti.BeginTransaction())
            {
                try
                {
                    // 0) Stok kontrolü (satırlar transaction bitene kadar kilitli kalır)
                    var eksikler = new List<string>();
                    foreach (var kalem in kalemler)
                    {
                        using (var komut = new MySqlCommand(
                            "SELECT urun_adi, birim, stok, satis_fiyati FROM urunler WHERE urun_id = @id FOR UPDATE;",
                            baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@id", kalem.UrunId);
                            using (var okuyucu = komut.ExecuteReader())
                            {
                                if (!okuyucu.Read())
                                {
                                    eksikler.Add(kalem.UrunAdi + ": ürün artık kayıtlı değil");
                                    continue;
                                }
                                if (okuyucu.GetDecimal("satis_fiyati") <= 0)
                                {
                                    eksikler.Add(kalem.UrunAdi + ": satışa kapalı (fiyat bekliyor)");
                                    continue;
                                }
                                decimal stok = okuyucu.GetDecimal("stok");
                                if (stok < kalem.Miktar)
                                {
                                    string birim = okuyucu.GetString("birim");
                                    eksikler.Add(string.Format(Bicim.Tr,
                                        "{0}: istenen {1:0.###} {3}, stokta {2:0.###} {3}",
                                        okuyucu.GetString("urun_adi"), kalem.Miktar, stok, birim));
                                }
                            }
                        }
                    }
                    if (eksikler.Count > 0)
                    {
                        islem.Rollback();
                        throw new StokYetersizException(eksikler);
                    }

                    // a) Fiş
                    using (var komut = new MySqlCommand(
                        "INSERT INTO satislar (kullanici_id, odeme_turu, toplam_tutar, alinan_tutar, para_ustu) " +
                        "VALUES (@kullaniciId, @odemeTuru, @toplam, @alinan, @paraUstu);", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@kullaniciId", Oturum.KullaniciID);
                        komut.Parameters.AddWithValue("@odemeTuru", odemeTuru);
                        komut.Parameters.AddWithValue("@toplam", toplamTutar);
                        komut.Parameters.AddWithValue("@alinan", (object)alinanTutar ?? DBNull.Value);
                        komut.Parameters.AddWithValue("@paraUstu", (object)paraUstu ?? DBNull.Value);
                        komut.ExecuteNonQuery();
                    }

                    // b) Yeni satis_id
                    uint satisId;
                    using (var komut = new MySqlCommand("SELECT LAST_INSERT_ID();", baglanti, islem))
                        satisId = Convert.ToUInt32(komut.ExecuteScalar());

                    // b + c) Kalemler ve stok düşümü
                    using (var detay = new MySqlCommand(
                        "INSERT INTO satis_detaylari (satis_id, urun_id, miktar, birim_fiyat) " +
                        "VALUES (@satisId, @urunId, @miktar, @birimFiyat);", baglanti, islem))
                    using (var stokDus = new MySqlCommand(
                        "UPDATE urunler SET stok = stok - @miktar WHERE urun_id = @urunId;", baglanti, islem))
                    {
                        detay.Parameters.Add("@satisId", MySqlDbType.UInt32).Value = satisId;
                        detay.Parameters.Add("@urunId", MySqlDbType.UInt32);
                        detay.Parameters.Add("@miktar", MySqlDbType.Decimal);
                        detay.Parameters.Add("@birimFiyat", MySqlDbType.Decimal);

                        stokDus.Parameters.Add("@miktar", MySqlDbType.Decimal);
                        stokDus.Parameters.Add("@urunId", MySqlDbType.UInt32);

                        foreach (var kalem in kalemler)
                        {
                            detay.Parameters["@urunId"].Value = kalem.UrunId;
                            detay.Parameters["@miktar"].Value = kalem.Miktar;
                            detay.Parameters["@birimFiyat"].Value = kalem.BirimFiyat;
                            detay.ExecuteNonQuery();

                            stokDus.Parameters["@miktar"].Value = kalem.Miktar;
                            stokDus.Parameters["@urunId"].Value = kalem.UrunId;
                            stokDus.ExecuteNonQuery();
                        }
                    }

                    islem.Commit();
                    return satisId;
                }
                catch (StokYetersizException)
                {
                    throw;   // zaten geri alındı
                }
                catch
                {
                    try { islem.Rollback(); } catch { /* bağlantı kopmuşsa sunucu zaten geri alır */ }
                    throw;
                }
            }
        }
    }
}
