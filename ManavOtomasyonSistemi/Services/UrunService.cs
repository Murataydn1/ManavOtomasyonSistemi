using System.Collections.Generic;
using System.Data;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Repositories;
using ManavOtomasyonSistemi.Validators;

namespace ManavOtomasyonSistemi.Services
{
    /// <summary>
    /// Ürün ve stok işlemlerinin iş kuralları. Alanlar formda UrunValidator ile
    /// doğrulanır (arada kullanıcıya onay sorulabildiği için); servis kayıt öncesi
    /// kuralları ve veritabanı sonuçlarını kullanıcı mesajına çevirir.
    /// Yetki kontrolleri UrunRepository'de de uygulanır.
    /// </summary>
    public static class UrunService
    {
        public static string[] Birimler => UrunRepository.Birimler;

        public static DataTable Listele() => UrunRepository.Listele();

        public static List<Kategori> KategorileriGetir() => SatisRepository.KategorileriGetir();

        public static IslemSonucu Ekle(string ad, uint kategoriId, string birim,
                                       decimal alis, decimal satis, decimal stok)
        {
            ad = ad.Trim();
            if (!UrunRepository.Ekle(ad, kategoriId, birim, alis, satis, stok))
                return IslemSonucu.Hata(
                    "'" + ad + "' adında bir ürün zaten var.\n" +
                    "Stok eklemek istiyorsanız listeden o ürünü seçip 'Stoğa Ekle'yi kullanın.",
                    UrunValidator.AlanUrunAdi);
            return IslemSonucu.Tamam();
        }

        public static IslemSonucu Guncelle(uint id, string ad, uint kategoriId, string birim,
                                           decimal alis, decimal satis, decimal mevcutStok)
        {
            var birimKontrol = UrunValidator.BirimDegisikligiDogrula(birim, mevcutStok);
            if (!birimKontrol.Basarili) return birimKontrol;

            ad = ad.Trim();
            if (!UrunRepository.Guncelle(id, ad, kategoriId, birim, alis, satis))
                return IslemSonucu.Hata("'" + ad + "' adında başka bir ürün zaten var.",
                    UrunValidator.AlanUrunAdi);
            return IslemSonucu.Tamam();
        }

        public static void StokEkle(uint id, decimal miktar) => UrunRepository.StokEkle(id, miktar);

        public static UrunSilSonucu Sil(uint id, out int satisSayisi) => UrunRepository.Sil(id, out satisSayisi);
    }
}
