using System;
using System.Security.Cryptography;

namespace ManavOtomasyonSistemi.Security
{
    /// <summary>
    /// Şifre hash işlemleri: tuzlanmış PBKDF2-SHA256
    /// (100.000 iterasyon, 16 bayt tuz, 32 bayt hash, Base64).
    /// </summary>
    public static class SifreYardimcisi
    {
        private const int TuzUzunlugu = 16;
        private const int HashUzunlugu = 32;
        private const int Iterasyon = 100000;

        /// <summary>Yeni rastgele tuz üretir ve şifreyi hashler (ikisi de Base64).</summary>
        public static (string tuz, string hash) Hashle(string sifre)
        {
            var tuz = new byte[TuzUzunlugu];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(tuz);
            return (Convert.ToBase64String(tuz), Convert.ToBase64String(HashHesapla(sifre, tuz)));
        }

        /// <summary>Girilen şifreyi kayıtlı tuz + hash ile sabit sürede karşılaştırır.</summary>
        public static bool Dogrula(string sifre, string tuzBase64, string hashBase64)
        {
            byte[] tuz = Convert.FromBase64String(tuzBase64);
            byte[] kayitliHash = Convert.FromBase64String(hashBase64);
            return SabitSurelikEsit(HashHesapla(sifre, tuz), kayitliHash);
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
