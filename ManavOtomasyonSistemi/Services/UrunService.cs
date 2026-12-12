using System.Collections.Generic;
using System.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Repositories;
using ManavOtomasyonSistemi.Validators;

namespace ManavOtomasyonSistemi.Services
{
    /// <summary>
    /// Ürün ve stok işlemlerinin iş kuralları. Alanlar formda UrunValidator ile
    /// doğrulanır (arada kullanıcıya onay sorulabildiği için); servis kayıt öncesi
    /// kuralları, görsel dosyalarını ve veritabanı sonuçlarını kullanıcı mesajına çevirir.
    /// Yetki kontrolleri UrunRepository'de de uygulanır.
    /// </summary>
    public static class UrunService
    {
        public static string[] Birimler => UrunRepository.Birimler;

        public static DataTable Listele() => UrunRepository.Listele();

        public static List<Kategori> KategorileriGetir() => SatisRepository.KategorileriGetir();

        /// <param name="gorselKaynak">Seçilen görselin diskteki yolu; görsel yoksa null.</param>
        public static IslemSonucu Ekle(string ad, uint kategoriId, string birim,
                                       decimal alis, decimal satis, decimal stok, string gorselKaynak = null)
        {
            string gorsel = null;
            if (gorselKaynak != null)
            {
                var kontrol = UrunValidator.GorselDogrula(gorselKaynak);
                if (!kontrol.Basarili) return kontrol;
                gorsel = GorselYardimcisi.Kaydet(gorselKaynak);
            }

            ad = ad.Trim();
            bool eklendi;
            try
            {
                eklendi = UrunRepository.Ekle(ad, kategoriId, birim, alis, satis, stok, gorsel);
            }
            catch
            {
                GorselYardimcisi.Sil(gorsel);   // kayıt olmadıysa kopyalanan dosya kalmasın
                throw;
            }

            if (!eklendi)
            {
                GorselYardimcisi.Sil(gorsel);
                return IslemSonucu.Hata(
                    "'" + ad + "' adında bir ürün zaten var.\n" +
                    "Stok eklemek istiyorsanız listeden o ürünü seçip 'Stoğa Ekle'yi kullanın.",
                    UrunValidator.AlanUrunAdi);
            }
            return IslemSonucu.Tamam();
        }

        /// <param name="yeniGorselKaynak">Yeni seçilen görselin yolu; değişmediyse null.</param>
        /// <param name="gorselKaldir">true ise ürünün görseli kaldırılır.</param>
        public static IslemSonucu Guncelle(uint id, string ad, uint kategoriId, string birim,
                                           decimal alis, decimal satis, decimal mevcutStok,
                                           string yeniGorselKaynak = null, bool gorselKaldir = false)
        {
            var birimKontrol = UrunValidator.BirimDegisikligiDogrula(birim, mevcutStok);
            if (!birimKontrol.Basarili) return birimKontrol;

            if (yeniGorselKaynak != null)
            {
                var kontrol = UrunValidator.GorselDogrula(yeniGorselKaynak);
                if (!kontrol.Basarili) return kontrol;
            }

            // Eski dosya adı ekrandan değil veritabanından alınır.
            string eskiGorsel = UrunRepository.GorselGetir(id);
            string yeniGorsel = gorselKaldir ? null : eskiGorsel;
            string kopyalanan = null;
            if (yeniGorselKaynak != null)
                yeniGorsel = kopyalanan = GorselYardimcisi.Kaydet(yeniGorselKaynak);

            ad = ad.Trim();
            bool guncellendi;
            try
            {
                guncellendi = UrunRepository.Guncelle(id, ad, kategoriId, birim, alis, satis, yeniGorsel);
            }
            catch
            {
                GorselYardimcisi.Sil(kopyalanan);
                throw;
            }

            if (!guncellendi)
            {
                GorselYardimcisi.Sil(kopyalanan);
                return IslemSonucu.Hata("'" + ad + "' adında başka bir ürün zaten var.",
                    UrunValidator.AlanUrunAdi);
            }

            if (eskiGorsel != null && eskiGorsel != yeniGorsel)
                GorselYardimcisi.Sil(eskiGorsel);   // artık kullanılmayan dosya
            return IslemSonucu.Tamam();
        }

        public static void StokEkle(uint id, decimal miktar) => UrunRepository.StokEkle(id, miktar);

        public static UrunSilSonucu Sil(uint id, out int satisSayisi)
        {
            string gorsel = UrunRepository.GorselGetir(id);
            var sonuc = UrunRepository.Sil(id, out satisSayisi);
            if (sonuc == UrunSilSonucu.Silindi)
                GorselYardimcisi.Sil(gorsel);
            return sonuc;
        }
    }
}
