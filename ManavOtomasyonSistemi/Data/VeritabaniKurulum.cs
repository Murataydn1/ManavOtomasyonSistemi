using System;
using System.IO;
using System.Text;
using MySql.Data.MySqlClient;
using ManavOtomasyonSistemi.Helpers;

namespace ManavOtomasyonSistemi.Data
{
    /// <summary>
    /// Program açılırken veritabanını hazırlar: programın içine gömülü
    /// Veritabani\manav_otomasyon_sistemi.sql betiğini çalıştırır.
    ///  - Veritabanı yoksa oluşturur, eksik tablo/sütunları tamamlar.
    ///  - Kullanıcı tablosu boşsa başlangıç yöneticisini ekler.
    /// Betik veri silmez ve tekrar çalıştırılabilir; bu yüzden her açılışta
    /// çalışması güvenlidir. Böylece başka bir bilgisayarda phpMyAdmin'e
    /// girmeden yalnızca WAMP açılarak program kullanılabilir.
    /// Başlangıç ürünlerinin görselleri de programın içinden Gorseller
    /// klasörüne (yoksa) kopyalanır.
    /// </summary>
    public static class VeritabaniKurulum
    {
        private const string KaynakAdi = "ManavOtomasyonSistemi.Veritabani.manav_otomasyon_sistemi.sql";

        /// <summary>Gömülü ürün görsellerinin kaynak adı öneki (csproj'daki LogicalName).</summary>
        private const string GorselOneki = "Gorsel:";

        /// <summary>Betiği çalıştırır. Bağlantı hatası olursa MySqlException fırlatır.</summary>
        public static void Hazirla()
        {
            var b = new MySqlConnectionStringBuilder(Veritabani.BaglantiCumlesi)
            {
                // Veritabanı henüz olmayabilir: sunucuya veritabanı seçmeden bağlan,
                // betik kendisi CREATE DATABASE + USE yapar.
                Database = "",
                // Betikteki @var / @sql gibi MySQL oturum değişkenleri için gerekli.
                AllowUserVariables = true
            };

            using (var baglanti = new MySqlConnection(b.ConnectionString))
            {
                baglanti.Open();
                new MySqlScript(baglanti, Betik()).Execute();
            }

            GorselleriKopyala();
        }

        /// <summary>
        /// Başlangıç ürünlerinin gömülü görsellerini Gorseller klasörüne yazar.
        /// Klasörde aynı adlı dosya varsa dokunmaz. Görsel yazılamazsa program
        /// yine açılır; yalnızca o ürünün resmi görünmez.
        /// </summary>
        private static void GorselleriKopyala()
        {
            var assembly = typeof(VeritabaniKurulum).Assembly;
            foreach (string kaynak in assembly.GetManifestResourceNames())
            {
                if (!kaynak.StartsWith(GorselOneki, StringComparison.Ordinal))
                    continue;

                try
                {
                    string hedef = Path.Combine(GorselYardimcisi.Klasor,
                                                Path.GetFileName(kaynak.Substring(GorselOneki.Length)));
                    if (File.Exists(hedef))
                        continue;

                    using (var akis = assembly.GetManifestResourceStream(kaynak))
                    using (var dosya = File.Create(hedef))
                        akis.CopyTo(dosya);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        /// <summary>Gömülü SQL betiğini, yorum satırlarından arındırılmış olarak okur.</summary>
        private static string Betik()
        {
            var assembly = typeof(VeritabaniKurulum).Assembly;
            using (var akis = assembly.GetManifestResourceStream(KaynakAdi))
            {
                if (akis == null)
                    throw new InvalidOperationException(
                        "Veritabanı kurulum betiği programın içinde bulunamadı (" + KaynakAdi + ").");

                using (var okuyucu = new StreamReader(akis, Encoding.UTF8))
                    return YorumlariTemizle(okuyucu.ReadToEnd());
            }
        }

        /// <summary>
        /// "--" yorumlarını kaldırır. Yorumlardaki kesme işaretleri (ör. "hash'i")
        /// MySqlScript'in komutları ';' ile bölmesini şaşırtmasın diye gerekli.
        /// Tırnak içindeki metne dokunmaz.
        /// </summary>
        private static string YorumlariTemizle(string sql)
        {
            var sonuc = new StringBuilder(sql.Length);
            foreach (string satir in sql.Replace("\r\n", "\n").Split('\n'))
            {
                bool tirnakIcinde = false;
                int kesim = satir.Length;
                for (int i = 0; i < satir.Length; i++)
                {
                    char c = satir[i];
                    if (c == '\'') tirnakIcinde = !tirnakIcinde;
                    else if (!tirnakIcinde && c == '-' && i + 1 < satir.Length && satir[i + 1] == '-')
                    {
                        kesim = i;
                        break;
                    }
                }
                string temiz = satir.Substring(0, kesim).TrimEnd();
                if (temiz.Length > 0)
                    sonuc.Append(temiz).Append('\n');
            }
            return sonuc.ToString();
        }
    }
}
