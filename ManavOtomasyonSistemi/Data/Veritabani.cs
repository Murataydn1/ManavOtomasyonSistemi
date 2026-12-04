using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace ManavOtomasyonSistemi.Data
{
    /// <summary>
    /// MySQL / MariaDB bağlantılarını tek yerden açar.
    /// Bağlantı cümlesi App.config içindeki "ManavDb" kaydından okunur.
    /// </summary>
    public static class Veritabani
    {
        private static string _baglantiCumlesi;

        public static string BaglantiCumlesi
        {
            get
            {
                if (_baglantiCumlesi == null)
                {
                    var ayar = ConfigurationManager.ConnectionStrings["ManavDb"];
                    if (ayar == null)
                        throw new InvalidOperationException(
                            "App.config içinde 'ManavDb' bağlantı cümlesi bulunamadı.");

                    _baglantiCumlesi = Duzenle(ayar.ConnectionString);
                }
                return _baglantiCumlesi;
            }
            set { _baglantiCumlesi = Duzenle(value); }
        }

        private static string Duzenle(string baglantiCumlesi)
        {
            var b = new MySqlConnectionStringBuilder(baglantiCumlesi);

            // .NET Framework 4.8, MySQL 8.x'in sunduğu TLS 1.3'ü SslStream'de
            // kabul etmiyor ("SslProtocolType geçerli değil" hatası). Sürüm
            // belirtilmemişse bağlantıyı TLS 1.2'ye sabitle.
            if (string.IsNullOrEmpty(b.TlsVersion))
                b.TlsVersion = "TLS 1.2";

            return b.ConnectionString;
        }

        /// <summary>Açık bir bağlantı döner; işiniz bitince using ile kapatın.</summary>
        public static MySqlConnection BaglantiAc()
        {
            var baglanti = new MySqlConnection(BaglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        /// <summary>Veritabanı hatalarını kullanıcıya gösterilecek Türkçe mesaja çevirir.</summary>
        public static string HataMesaji(Exception hata)
        {
            if (hata is MySqlException mh)
            {
                // MySql.Data bağlantı/kimlik hatalarını bazen iç içe sarar (dıştaki Number = 0).
                var kod = (MySqlErrorCode)mh.Number;
                if (mh.Number == 0 && mh.InnerException is MySqlException ic)
                    kod = (MySqlErrorCode)ic.Number;

                switch (kod)
                {
                    case MySqlErrorCode.UnableToConnectToHost:
                        return "Veritabanı sunucusuna bağlanılamadı.\n" +
                               "WAMP Server'ın çalıştığından (simge yeşil) emin olun.";
                    case MySqlErrorCode.UnknownDatabase:
                        return "'manav_otomasyon' veritabanı bulunamadı.\n" +
                               "phpMyAdmin > İçe Aktar ile Veritabani\\manav_otomasyon.sql dosyasını yükleyin.";
                    case MySqlErrorCode.AccessDenied:
                    case MySqlErrorCode.DatabaseAccessDenied:
                        return "Veritabanı kullanıcı adı veya şifresi hatalı.\n" +
                               "App.config içindeki bağlantı cümlesini kontrol edin.";
                }
                return "Veritabanı hatası: " + mh.Message;
            }
            return "Beklenmeyen hata: " + hata.Message;
        }
    }
}
