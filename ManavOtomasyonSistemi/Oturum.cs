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
        // Yetki kontrolleri için rol sorulmaz: Security.Yetki.Var(Politika.X) kullanılır.

        public static void Baslat(Kullanici kullanici) => AktifKullanici = kullanici;
        public static void Kapat() => AktifKullanici = null;
    }
}
