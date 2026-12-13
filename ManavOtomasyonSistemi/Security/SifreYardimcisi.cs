using System;
using System.Security.Cryptography;

namespace ManavOtomasyonSistemi.Security
{
    /// <summary>
    /// Şifre hash işlemleri: tuzlanmış PBKDF2-SHA256
    /// (100.000 iterasyon, 16 bayt tuz, 32 bayt hash).
    /// Veritabanında tek sütunda "tuzBase64:hashBase64" biçiminde saklanır;
    /// tuz her kullanıcıya özel rastgele üretilir ve doğrulamada bu metinden okunur.
    /// </summary>
    public static class SifreYardimcisi
    {
        private const int TuzUzunlugu = 16;
        private const int HashUzunlugu = 32;
        private const int Iterasyon = 100000;
        private const char Ayrac = ':';   // Base64 içinde geçmez

        /// <summary>Yeni rastgele tuz üretir, şifreyi hashler ve "tuz:hash" metnini döner.</summary>
        public static string Hashle(string sifre)
        {
            var tuz = new byte[TuzUzunlugu];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(tuz);
            return Convert.ToBase64String(tuz) + Ayrac + Convert.ToBase64String(HashHesapla(sifre, tuz));
        }

        /// <summary>Girilen şifreyi kayıtlı "tuz:hash" metniyle sabit sürede karşılaştırır.</summary>
        public static bool Dogrula(string sifre, string kayitli)
        {
            if (string.IsNullOrEmpty(kayitli)) return false;
            string[] parcalar = kayitli.Split(Ayrac);
            if (parcalar.Length != 2) return false;
            try
            {
                byte[] tuz = Convert.FromBase64String(parcalar[0]);
                byte[] kayitliHash = Convert.FromBase64String(parcalar[1]);
                return SabitSurelikEsit(HashHesapla(sifre, tuz), kayitliHash);
            }
            catch (FormatException)
            {
                return false;   // bozuk kayıt: giriş reddedilir
            }
        }

        private static byte[] HashHesapla(string sifre, byte[] tuz)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, Iterasyon, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(HashUzunlugu);
        }

        private static bool SabitSurelikEsit(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}
