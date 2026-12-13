namespace ManavOtomasyonSistemi.Security
{
    /// <summary>
    /// Uygulamadaki yetki politikaları. Kod rol adı sormaz, "bu politikayı
    /// karşılıyor mu?" diye sorar; hangi rolün hangi politikayı karşıladığı
    /// tek yerde, <see cref="Yetki"/> sınıfındaki tabloda tanımlıdır.
    /// </summary>
    public enum Politika
    {
        /// <summary>Satış ekranını kullanma ve satış kaydetme.</summary>
        SatisYap,

        /// <summary>Kullanıcı ekleme, güncelleme, yetki silme, kişi silme.</summary>
        KullaniciYonetimi,

        /// <summary>Ürün Yönetimi ekranı: ürün listesi, stok girişi, fiyatsız yeni ürün.</summary>
        UrunYonetimi,

        /// <summary>Ürün bilgisi ve fiyatını değiştirme, ürün silme.</summary>
        UrunDuzenleme,

        /// <summary>Kasa ve Raporlar ekranı (kısıtlı: yalnızca bugün ve kendi satışları).</summary>
        RaporGoruntule,

        /// <summary>Raporlarda istenen tarih aralığı ve tüm kasiyerlerin satışları.</summary>
        TumRaporlar,

        /// <summary>Raporlarda tahmini net kâr.</summary>
        NetKarGoruntule
    }
}
