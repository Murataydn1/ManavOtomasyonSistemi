using System;
using System.Data;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Repositories;
using ManavOtomasyonSistemi.Validators;

namespace ManavOtomasyonSistemi.Services
{
    /// <summary>
    /// Kullanıcı işlemlerinin iş kuralları: giriş, doğrulama, son yönetici koruması
    /// ve kişinin kendi hesabına zarar vermesini engelleme.
    /// Veritabanı hataları exception olarak yukarı (forma) iletilir.
    /// </summary>
    public static class KullaniciService
    {
        private const string SonYoneticiMesaji = "Sistemde en az bir aktif yönetici kalmalıdır.";

        // ------------------------------------------------------------ Giriş

        /// <summary>Bilgiler doğruysa oturumu başlatır.</summary>
        public static GirisSonucu GirisYap(string kullaniciAdi, string sifre)
        {
            var sonuc = KullaniciRepository.GirisYap(kullaniciAdi.Trim(), sifre, out Kullanici kullanici);
            if (sonuc == GirisSonucu.Basarili)
                Oturum.Baslat(kullanici);
            return sonuc;
        }

        // ------------------------------------------------ Kullanıcı yönetimi

        public static DataTable Listele(bool pasifleriDeGoster)
        {
            YoneticiGerekli();
            return KullaniciRepository.Listele(pasifleriDeGoster);
        }

        public static IslemSonucu Ekle(string adSoyad, string kullaniciAdi, string sifre, string rol)
        {
            YoneticiGerekli();
            var dogrulama = KullaniciValidator.Dogrula(adSoyad, kullaniciAdi, sifre, rol, sifreZorunlu: true);
            if (!dogrulama.Basarili) return dogrulama;

            if (!KullaniciRepository.Ekle(kullaniciAdi.Trim(), adSoyad.Trim(), sifre, rol))
                return IslemSonucu.Hata("Bu kullanıcı adı zaten kullanılıyor (pasif bir hesap da olabilir).",
                    KullaniciValidator.AlanKullaniciAdi);

            return IslemSonucu.Tamam();
        }

        /// <summary>Kullanıcıyı günceller. yeniSifre boşsa mevcut şifre korunur.</summary>
        public static IslemSonucu Guncelle(uint id, string mevcutRol, bool aktifMi,
                                           string adSoyad, string kullaniciAdi, string yeniRol, string yeniSifre)
        {
            YoneticiGerekli();
            var dogrulama = KullaniciValidator.Dogrula(adSoyad, kullaniciAdi, yeniSifre, yeniRol, sifreZorunlu: false);
            if (!dogrulama.Basarili) return dogrulama;

            bool yoneticilikKalkiyor = Roller.YoneticiMi(mevcutRol) && !Roller.YoneticiMi(yeniRol);
            if (yoneticilikKalkiyor)
            {
                if (id == Oturum.KullaniciId)
                    return IslemSonucu.Hata("Kendi yönetici yetkinizi kaldıramazsınız.", KullaniciValidator.AlanRol);
                if (aktifMi && KullaniciRepository.DigerAktifYoneticiSayisi(id) == 0)
                    return IslemSonucu.Hata(SonYoneticiMesaji, KullaniciValidator.AlanRol);
            }

            kullaniciAdi = kullaniciAdi.Trim();
            adSoyad = adSoyad.Trim();
            if (!KullaniciRepository.Guncelle(id, kullaniciAdi, adSoyad, yeniRol, yeniSifre))
                return IslemSonucu.Hata("Bu kullanıcı adı başka bir hesapta kullanılıyor.",
                    KullaniciValidator.AlanKullaniciAdi);

            // Yönetici kendi bilgisini değiştirdiyse oturumu da güncelle.
            if (id == Oturum.KullaniciId)
            {
                Oturum.Baslat(new Kullanici
                {
                    Id = id,
                    KullaniciAdi = kullaniciAdi,
                    AdSoyad = adSoyad,
                    Rol = yeniRol,
                    AktifMi = true
                });
            }
            return IslemSonucu.Tamam();
        }

        /// <summary>Aktif/Pasif değişikliğine engel var mı? (Onay sorulmadan önce çağrılır.)</summary>
        public static IslemSonucu DurumDegisikligiKontrol(uint id, string rol, bool yeniDurum)
        {
            if (yeniDurum)
            {
                if (rol == Roller.Yetkisiz)
                    return IslemSonucu.Hata("Bu kullanıcının yetkileri silinmiş.\n" +
                                            "Aktif yapmadan önce bir rol seçip Güncelle'ye basın.",
                                            KullaniciValidator.AlanRol);
                return IslemSonucu.Tamam();
            }

            if (id == Oturum.KullaniciId)
                return IslemSonucu.Hata("Kendi hesabınızı pasif yapamazsınız.");
            if (Roller.YoneticiMi(rol) && KullaniciRepository.DigerAktifYoneticiSayisi(id) == 0)
                return IslemSonucu.Hata(SonYoneticiMesaji);
            return IslemSonucu.Tamam();
        }

        public static IslemSonucu DurumDegistir(uint id, string rol, bool yeniDurum)
        {
            YoneticiGerekli();
            var kontrol = DurumDegisikligiKontrol(id, rol, yeniDurum);
            if (!kontrol.Basarili) return kontrol;

            KullaniciRepository.DurumDegistir(id, yeniDurum);
            return IslemSonucu.Tamam();
        }

        /// <summary>Yetkileri silmeye engel var mı? (Onay sorulmadan önce çağrılır.)</summary>
        public static IslemSonucu YetkiSilmeKontrol(uint id, string rol, bool aktifMi) =>
            KaldirmaKontrol(id, rol, aktifMi, "Kendi yetkilerinizi silemezsiniz.");

        public static IslemSonucu YetkileriSil(uint id, string rol, bool aktifMi)
        {
            YoneticiGerekli();
            var kontrol = YetkiSilmeKontrol(id, rol, aktifMi);
            if (!kontrol.Basarili) return kontrol;

            KullaniciRepository.YetkileriSil(id);
            return IslemSonucu.Tamam();
        }

        /// <summary>Kalıcı silmeye engel var mı? (Onay sorulmadan önce çağrılır.)</summary>
        public static IslemSonucu SilmeKontrol(uint id, string rol, bool aktifMi) =>
            KaldirmaKontrol(id, rol, aktifMi, "Kendi hesabınızı silemezsiniz.");

        public static IslemSonucu Sil(uint id, string rol, bool aktifMi)
        {
            YoneticiGerekli();
            var kontrol = SilmeKontrol(id, rol, aktifMi);
            if (!kontrol.Basarili) return kontrol;

            KullaniciRepository.Sil(id);
            return IslemSonucu.Tamam();
        }

        // ------------------------------------------------------- Yardımcılar

        private static IslemSonucu KaldirmaKontrol(uint id, string rol, bool aktifMi, string kendiMesaji)
        {
            if (id == Oturum.KullaniciId)
                return IslemSonucu.Hata(kendiMesaji);
            if (Roller.YoneticiMi(rol) && aktifMi && KullaniciRepository.DigerAktifYoneticiSayisi(id) == 0)
                return IslemSonucu.Hata(SonYoneticiMesaji);
            return IslemSonucu.Tamam();
        }

        private static void YoneticiGerekli()
        {
            if (!Oturum.YoneticiMi)
                throw new UnauthorizedAccessException("Bu işlem için yönetici yetkisi gerekir.");
        }
    }
}
