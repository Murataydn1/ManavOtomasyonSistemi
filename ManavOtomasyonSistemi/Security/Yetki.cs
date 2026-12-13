using System;
using System.Collections.Generic;
using System.Linq;
using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi.Security
{
    /// <summary>
    /// Politika tabanlı yetkilendirme. Her politikanın hangi rollere açık olduğu
    /// ve yetki yoksa gösterilecek mesaj aşağıdaki tek tabloda durur; bir rolün
    /// yetkisini değiştirmek için yalnızca bu tablo düzenlenir.
    ///
    ///  - Ekranlar düğmeyi göstermek/gizlemek için <see cref="Var"/> kullanır.
    ///  - Servis ve repository katmanı işlemden önce <see cref="Gerekli"/> çağırır;
    ///    böylece ekran atlanırsa bile yetkisiz işlem veritabanına ulaşmaz.
    /// </summary>
    public static class Yetki
    {
        private sealed class Kural
        {
            public Kural(string mesaj, params string[] roller)
            {
                Mesaj = mesaj;
                Roller = roller;
            }

            public string Mesaj { get; }
            public string[] Roller { get; }
        }

        private static readonly Dictionary<Politika, Kural> Kurallar = new Dictionary<Politika, Kural>
        {
            [Politika.SatisYap] = new Kural("Satış yapma yetkiniz yok.",
                Models.Roller.Yonetici, Models.Roller.Kasiyer, Models.Roller.Personel),

            [Politika.KullaniciYonetimi] = new Kural("Bu işlem için yönetici yetkisi gerekir.",
                Models.Roller.Yonetici),

            [Politika.UrunYonetimi] = new Kural("Ürün ve stok işlemleri için yetkiniz yok.",
                Models.Roller.Yonetici, Models.Roller.Personel),

            [Politika.UrunDuzenleme] = new Kural("Ürün bilgisi, fiyat ve silme işlemleri yalnızca yöneticiye açıktır.",
                Models.Roller.Yonetici),

            [Politika.RaporGoruntule] = new Kural("Raporları görüntüleme yetkiniz yok.",
                Models.Roller.Yonetici, Models.Roller.Kasiyer),

            [Politika.TumRaporlar] = new Kural("Geçmiş tarihli ve tüm kasiyerlere ait raporlar yalnızca yöneticiye açıktır.",
                Models.Roller.Yonetici),

            [Politika.NetKarGoruntule] = new Kural("Net kâr bilgisi yalnızca yöneticiye açıktır.",
                Models.Roller.Yonetici)
        };

        /// <summary>Oturumdaki kullanıcı bu politikayı karşılıyor mu?</summary>
        public static bool Var(Politika politika) =>
            Oturum.GirisYapildi && RolKarsilarMi(Oturum.Rol, politika);

        /// <summary>Verilen rol bu politikayı karşılıyor mu? (Oturumdan bağımsız.)</summary>
        public static bool RolKarsilarMi(string rol, Politika politika)
        {
            if (string.IsNullOrEmpty(rol)) return false;
            if (Models.Roller.YoneticiMi(rol)) rol = Models.Roller.Yonetici;   // 'Yonetici' yazımı da sayılır
            return KuralGetir(politika).Roller.Contains(rol);
        }

        /// <summary>Politika karşılanmıyorsa UnauthorizedAccessException fırlatır.</summary>
        public static void Gerekli(Politika politika)
        {
            if (!Var(politika))
                throw new UnauthorizedAccessException(Mesaj(politika));
        }

        /// <summary>Yetki yoksa kullanıcıya gösterilecek mesaj.</summary>
        public static string Mesaj(Politika politika) => KuralGetir(politika).Mesaj;

        private static Kural KuralGetir(Politika politika)
        {
            if (!Kurallar.TryGetValue(politika, out var kural))
                throw new InvalidOperationException("Tanımsız yetki politikası: " + politika);
            return kural;
        }
    }
}
