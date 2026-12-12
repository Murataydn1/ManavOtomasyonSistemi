using System;
using System.Globalization;
using System.IO;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Repositories;

namespace ManavOtomasyonSistemi.Validators
{
    /// <summary>Ürün formundaki alanların kuralları (ad, kategori, birim, fiyat, stok).</summary>
    public static class UrunValidator
    {
        public const string AlanUrunAdi = "UrunAdi";
        public const string AlanKategori = "Kategori";
        public const string AlanBirim = "Birim";
        public const string AlanAlisFiyati = "AlisFiyati";
        public const string AlanSatisFiyati = "SatisFiyati";
        public const string AlanStok = "Stok";
        public const string AlanGorsel = "Gorsel";

        public const long MaxGorselBoyutu = 10 * 1024 * 1024;   // 10 MB

        public const decimal MaxFiyat = 99999999.99m;   // DECIMAL(10,2)
        public const decimal MaxStok = 9999999.999m;    // DECIMAL(10,3)

        /// <summary>"12,50" ya da "12.50" biçimindeki metni sayıya çevirir.</summary>
        public static bool SayiCoz(string metin, out decimal deger)
        {
            metin = (metin ?? "").Trim().Replace('.', ',');
            return decimal.TryParse(metin, NumberStyles.AllowDecimalPoint, Bicim.Tr, out deger);
        }

        public static bool KgMi(string birim) => birim == "kg";

        /// <summary>
        /// Ürün bilgisi ve fiyatları doğrular. fiyatGirilir false ise (Personel)
        /// fiyatlar okunmaz, 0 döner.
        /// </summary>
        public static IslemSonucu BilgileriDogrula(string ad, uint? kategoriId, string birim,
                                                   string alisMetni, string satisMetni, bool fiyatGirilir,
                                                   out decimal alis, out decimal satis)
        {
            alis = satis = 0;
            ad = ad?.Trim() ?? "";

            if (ad.Length == 0)
                return IslemSonucu.Hata("Ürün adı boş olamaz.", AlanUrunAdi);
            if (ad.Length > 100)
                return IslemSonucu.Hata("Ürün adı en fazla 100 karakter olabilir.", AlanUrunAdi);
            if (!kategoriId.HasValue)
                return IslemSonucu.Hata("Lütfen bir kategori seçin.", AlanKategori);
            if (birim == null)
                return IslemSonucu.Hata("Lütfen bir birim seçin.", AlanBirim);
            if (Array.IndexOf(UrunRepository.Birimler, birim) < 0)
                return IslemSonucu.Hata("Geçersiz birim: " + birim, AlanBirim);

            if (fiyatGirilir)
            {
                if (!SayiCoz(alisMetni, out alis) || alis < 0 || alis > MaxFiyat)
                    return IslemSonucu.Hata("Geçerli bir alış fiyatı girin (örnek: 12,50).", AlanAlisFiyati);
                if (!SayiCoz(satisMetni, out satis) || satis <= 0 || satis > MaxFiyat)
                    return IslemSonucu.Hata("Geçerli bir satış fiyatı girin (örnek: 19,90).", AlanSatisFiyati);
            }

            alis = Math.Round(alis, 2);
            satis = Math.Round(satis, 2);
            return IslemSonucu.Tamam();
        }

        /// <summary>Satış fiyatı alıştan düşükse true (form kullanıcıya onaylatır).</summary>
        public static bool ZararinaSatis(decimal alis, decimal satis) => satis < alis;

        /// <summary>Stok miktarı: kg için en fazla 3 ondalık, adet/demet için tam sayı.</summary>
        public static IslemSonucu StokDogrula(string metin, string birim, bool sifirOlabilir, out decimal miktar)
        {
            bool kg = KgMi(birim);
            if (!SayiCoz(metin, out miktar) || miktar < 0 || (!sifirOlabilir && miktar == 0))
                return IslemSonucu.Hata(sifirOlabilir ? "Geçerli bir stok miktarı girin."
                                                      : "Eklenecek miktar 0'dan büyük olmalı.", AlanStok);
            if (miktar != Math.Round(miktar, kg ? 3 : 0))
                return IslemSonucu.Hata(kg ? "kg için en fazla 3 ondalık hane girilebilir (örnek: 12,500)."
                                           : "adet / demet için tam sayı girin.", AlanStok);
            if (miktar > MaxStok)
                return IslemSonucu.Hata("Stok miktarı çok büyük.", AlanStok);
            return IslemSonucu.Tamam();
        }

        /// <summary>Seçilen görsel dosyasının uzantısını, boyutunu ve açılabilirliğini kontrol eder.</summary>
        public static IslemSonucu GorselDogrula(string yol)
        {
            if (string.IsNullOrWhiteSpace(yol) || !File.Exists(yol))
                return IslemSonucu.Hata("Seçilen görsel dosyası bulunamadı.", AlanGorsel);

            string uzanti = Path.GetExtension(yol).ToLowerInvariant();
            if (Array.IndexOf(GorselYardimcisi.Uzantilar, uzanti) < 0)
                return IslemSonucu.Hata("Yalnızca JPG, PNG, BMP veya GIF görsel seçilebilir.", AlanGorsel);

            if (new FileInfo(yol).Length > MaxGorselBoyutu)
                return IslemSonucu.Hata("Görsel en fazla 10 MB olabilir.", AlanGorsel);

            using (var deneme = GorselYardimcisi.OnizlemeYukle(yol, 16, 16))
                if (deneme == null)
                    return IslemSonucu.Hata("Dosya açılamadı; geçerli bir görsel değil.", AlanGorsel);

            return IslemSonucu.Tamam();
        }

        /// <summary>Ondalıklı stoğu olan ürünün birimi adet/demet yapılamaz.</summary>
        public static IslemSonucu BirimDegisikligiDogrula(string yeniBirim, decimal mevcutStok)
        {
            if (!KgMi(yeniBirim) && mevcutStok != Math.Truncate(mevcutStok))
                return IslemSonucu.Hata(
                    "Mevcut stok ondalıklı (" + Bicim.Miktar(mevcutStok, true) + ").\n" +
                    "Birimi '" + yeniBirim + "' yapmadan önce stoğu tam sayıya getirin.", AlanBirim);
            return IslemSonucu.Tamam();
        }
    }
}
