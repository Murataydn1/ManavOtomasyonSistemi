using System;
using System.Collections.Generic;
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

        /// <summary>
        /// Sepeti doğrular ve satışı kaydeder; yeni fiş numarasını döner.
        /// Stok yetmezse StokYetersizException, geçersiz sepette ArgumentException fırlatır.
        /// </summary>
        public static uint SatisYap(IList<SepetKalemi> kalemler, string odemeTuru)
        {
            if (!Oturum.GirisYapildi)
                throw new UnauthorizedAccessException("Satış için giriş yapılmalı.");

            var dogrulama = SatisValidator.SatisDogrula(kalemler, odemeTuru);
            if (!dogrulama.Basarili)
                throw new ArgumentException(dogrulama.Mesaj);

            return SatisRepository.SatisKaydet(kalemler, odemeTuru);
        }
    }
}
