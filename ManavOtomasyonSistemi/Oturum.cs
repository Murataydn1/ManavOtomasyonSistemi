using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi
{
    /// <summary>Giriş yapan kullanıcının bilgilerini formlar arasında taşır.</summary>
    public static class Oturum
    {
        public static Kullanici AktifKullanici { get; private set; }

        public static bool GirisYapildi => AktifKullanici != null;
        public static uint KullaniciId => AktifKullanici?.Id ?? 0;
        /// <summary>KullaniciId ile aynı (satış ekranında bu yazımla kullanılıyor).</summary>
        public static uint KullaniciID => KullaniciId;
        public static string KullaniciAdi => AktifKullanici?.KullaniciAdi;
        public static string AdSoyad => AktifKullanici?.AdSoyad;
        public static string Rol => AktifKullanici?.Rol;
        public static bool YoneticiMi => GirisYapildi && Roller.YoneticiMi(Rol);
        public static bool PersonelMi => GirisYapildi && Rol == Roller.Personel;
        public static bool KasiyerMi => GirisYapildi && Rol == Roller.Kasiyer;

        /// <summary>Kasa ve Raporlar ekranı: Yönetici (tam), Kasiyer (yalnızca bugün ve kendi satışları).</summary>
        public static bool RaporlariAcabilir => YoneticiMi || KasiyerMi;

        /// <summary>Ürün Yönetimi ekranını açabilir mi? (Yönetici: tam yetki, Personel: sadece stok girişi)</summary>
        public static bool UrunYonetimiAcabilir => YoneticiMi || PersonelMi;

        public static void Baslat(Kullanici kullanici) => AktifKullanici = kullanici;
        public static void Kapat() => AktifKullanici = null;
    }
}
