using System;
using System.Collections.Generic;
using System.Linq;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Repositories;
using ManavOtomasyonSistemi.Validators;

namespace ManavOtomasyonSistemi.Services
{
    /// <summary>Satış ekranının iş akışı: ürün/kategori listesi ve satışı kaydetme.</summary>
    public static class SatisService
    {
        public static List<Kategori> KategorileriGetir() => SatisRepository.KategorileriGetir();

        public static List<Urun> UrunleriGetir() => SatisRepository.UrunleriGetir();

        /// <summary>Nakit ödemede müşteriye verilecek para üstü (alinan &gt;= toplam varsayılır).</summary>
        public static decimal ParaUstuHesapla(decimal toplam, decimal alinan) =>
            Math.Round(alinan - toplam, 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Kasiyere önerilecek hızlı tutarlar: tam tutar ve toplamı karşılayan
        /// ilk 10 / 50 / 100 / 200 katları (tekrarsız, küçükten büyüğe, en fazla 5 tane).
        /// </summary>
        public static List<decimal> HizliTutarlar(decimal toplam)
        {
            var liste = new List<decimal> { toplam };
            foreach (var adim in new[] { 10m, 50m, 100m, 200m })
            {
                decimal tutar = Math.Ceiling(toplam / adim) * adim;
                if (tutar > 0 && !liste.Contains(tutar))
                    liste.Add(tutar);
            }
            liste.Sort();
            return liste.Count > 5 ? liste.GetRange(0, 5) : liste;
        }

        /// <summary>
        /// Sepeti doğrular ve satışı kaydeder; yeni fiş numarasını döner.
        /// Nakitte alinanTutar verilirse para üstü burada, sepet toplamından yeniden
        /// hesaplanıp fişe yazılır (ekrandan gelen değere güvenilmez).
        /// Stok yetmezse StokYetersizException, geçersiz sepette ArgumentException fırlatır.
        /// </summary>
        public static uint SatisYap(IList<SepetKalemi> kalemler, string odemeTuru, decimal? alinanTutar = null)
        {
            if (!Oturum.GirisYapildi)
                throw new UnauthorizedAccessException("Satış için giriş yapılmalı.");

            var dogrulama = SatisValidator.SatisDogrula(kalemler, odemeTuru);
            if (!dogrulama.Basarili)
                throw new ArgumentException(dogrulama.Mesaj);

            decimal? paraUstu = null;
            if (alinanTutar.HasValue)
            {
                if (odemeTuru != "Nakit")
                    throw new ArgumentException("Alınan tutar yalnızca nakit satışta girilir.");

                decimal toplam = kalemler.Sum(k => k.AraToplam);
                var tutarKontrol = SatisValidator.AlinanTutarDogrula(alinanTutar.Value, toplam);
                if (!tutarKontrol.Basarili)
                    throw new ArgumentException(tutarKontrol.Mesaj);

                paraUstu = ParaUstuHesapla(toplam, alinanTutar.Value);
            }

            return SatisRepository.SatisKaydet(kalemler, odemeTuru, alinanTutar, paraUstu);
        }
    }
}
