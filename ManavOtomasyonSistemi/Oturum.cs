namespace ManavOtomasyonSistemi
{
    public class Kullanici
    {
        public uint Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string AdSoyad { get; set; }
        public string Rol { get; set; }
    }

    /// <summary>Giriş yapan kullanıcının bilgilerini uygulama boyunca tutar.</summary>
    public static class Oturum
    {
        public static Kullanici AktifKullanici { get; private set; }

        public static bool GirisYapildi => AktifKullanici != null;
        public static uint KullaniciId => AktifKullanici?.Id ?? 0;
        public static string AdSoyad => AktifKullanici?.AdSoyad;
        public static string Rol => AktifKullanici?.Rol;
        public static bool YoneticiMi => Rol == "Yönetici";

        public static void Baslat(Kullanici kullanici) => AktifKullanici = kullanici;
        public static void Kapat() => AktifKullanici = null;
    }
}
