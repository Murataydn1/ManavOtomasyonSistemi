using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi.Validators
{
    /// <summary>Kullanıcı formundaki alanların kuralları.</summary>
    public static class KullaniciValidator
    {
        public const string AlanAdSoyad = "AdSoyad";
        public const string AlanKullaniciAdi = "KullaniciAdi";
        public const string AlanSifre = "Sifre";
        public const string AlanRol = "Rol";

        public const int MinKullaniciAdiUzunlugu = 3;
        public const int MinSifreUzunlugu = 6;

        /// <param name="sifreZorunlu">Eklemede true; güncellemede boş şifre "değiştirme" demektir.</param>
        public static IslemSonucu Dogrula(string adSoyad, string kullaniciAdi, string sifre,
                                          string rol, bool sifreZorunlu)
        {
            adSoyad = adSoyad?.Trim() ?? "";
            kullaniciAdi = kullaniciAdi?.Trim() ?? "";
            sifre = sifre ?? "";

            if (adSoyad.Length == 0 || kullaniciAdi.Length == 0)
                return IslemSonucu.Hata("Ad soyad ve kullanıcı adı boş olamaz.",
                    adSoyad.Length == 0 ? AlanAdSoyad : AlanKullaniciAdi);

            if (adSoyad.Length > 100)
                return IslemSonucu.Hata("Ad soyad en fazla 100 karakter olabilir.", AlanAdSoyad);

            if (kullaniciAdi.Length < MinKullaniciAdiUzunlugu || kullaniciAdi.Contains(" "))
                return IslemSonucu.Hata("Kullanıcı adı en az 3 karakter olmalı ve boşluk içermemeli.",
                    AlanKullaniciAdi);

            if (kullaniciAdi.Length > 50)
                return IslemSonucu.Hata("Kullanıcı adı en fazla 50 karakter olabilir.", AlanKullaniciAdi);

            if (sifreZorunlu && sifre.Length == 0)
                return IslemSonucu.Hata("Yeni kullanıcı için şifre girin.", AlanSifre);

            if (sifre.Length > 0 && sifre.Length < MinSifreUzunlugu)
                return IslemSonucu.Hata("Şifre en az 6 karakter olmalıdır.", AlanSifre);

            if (string.IsNullOrEmpty(rol))
                return IslemSonucu.Hata("Lütfen bir rol seçin.", AlanRol);

            if (System.Array.IndexOf(Roller.Tumu, rol) < 0)
                return IslemSonucu.Hata("Geçersiz rol: " + rol, AlanRol);

            return IslemSonucu.Tamam();
        }
    }
}
