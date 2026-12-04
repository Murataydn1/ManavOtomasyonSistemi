using System.Collections.Generic;
using System.Globalization;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi.Validators
{
    /// <summary>Satış ekranı kuralları: sepete ekleme miktarı, sepet ve ödeme türü.</summary>
    public static class SatisValidator
    {
        public const string AlanMiktar = "Miktar";

        public static readonly string[] OdemeTurleri = { "Nakit", "Kart" };

        /// <summary>Seçili ürün için girilen miktarı ve stok yeterliliğini (sepettekiyle birlikte) kontrol eder.</summary>
        public static IslemSonucu SepeteEklemeDogrula(Urun urun, string miktarMetni, decimal sepettekiMiktar,
                                                      out decimal miktar)
        {
            miktar = 0;
            if (urun == null)
                return IslemSonucu.Hata("Önce soldan bir ürün seçin.");

            if (!decimal.TryParse(miktarMetni, NumberStyles.AllowDecimalPoint, Bicim.Tr, out miktar) || miktar <= 0)
                return IslemSonucu.Hata("Geçerli bir miktar girin (örnek: 1,250).", AlanMiktar);

            if (!urun.OndalikliMi && miktar != decimal.Truncate(miktar))
                return IslemSonucu.Hata(urun.Birim + " için tam sayı girin.", AlanMiktar);

            if (sepettekiMiktar + miktar > urun.Stok)
                return IslemSonucu.Hata(string.Format(Bicim.Tr,
                    "{0} için stok yetersiz.\nStok: {1} {3}\nSepette: {2} {3}",
                    urun.Ad,
                    Bicim.Miktar(urun.Stok, urun.OndalikliMi),
                    Bicim.Miktar(sepettekiMiktar, urun.OndalikliMi),
                    urun.Birim), AlanMiktar);

            return IslemSonucu.Tamam();
        }

        public static IslemSonucu SatisDogrula(IList<SepetKalemi> kalemler, string odemeTuru)
        {
            if (kalemler == null || kalemler.Count == 0)
                return IslemSonucu.Hata("Sepet boş.");
            if (System.Array.IndexOf(OdemeTurleri, odemeTuru) < 0)
                return IslemSonucu.Hata("Geçersiz ödeme türü: " + odemeTuru);
            foreach (var k in kalemler)
                if (k.Miktar <= 0 || k.BirimFiyat <= 0)
                    return IslemSonucu.Hata(k.UrunAdi + ": geçersiz miktar veya fiyat.");
            return IslemSonucu.Tamam();
        }
    }
}
