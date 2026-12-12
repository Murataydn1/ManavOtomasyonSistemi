using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ManavOtomasyonSistemi.Helpers
{
    /// <summary>
    /// Ürün görsellerinin dosya işlemleri. Görseller veritabanına değil, bir klasöre
    /// kaydedilir; veritabanında yalnızca dosya adı (ör. 3f2a...e1.jpg) tutulur.
    /// Klasör App.config'teki "GorselKlasoru" ayarından okunur; boşsa
    /// C:\ProgramData\ManavOtomasyonSistemi\Gorseller kullanılır.
    /// </summary>
    public static class GorselYardimcisi
    {
        /// <summary>Kaydedilen görselin uzun kenarı en fazla bu kadar piksel olur.</summary>
        public const int MaxKenar = 600;

        public static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        public const string DosyaFiltresi =
            "Görsel dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

        private static string _klasor;

        public static string Klasor
        {
            get
            {
                if (_klasor == null)
                {
                    string ayar = ConfigurationManager.AppSettings["GorselKlasoru"];
                    _klasor = string.IsNullOrWhiteSpace(ayar)
                        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                                       "ManavOtomasyonSistemi", "Gorseller")
                        : Environment.ExpandEnvironmentVariables(ayar.Trim());
                }
                Directory.CreateDirectory(_klasor);
                return _klasor;
            }
        }

        /// <summary>
        /// Seçilen dosyayı küçültüp Gorseller klasörüne benzersiz adla kopyalar,
        /// yeni dosya adını döner. Kaynak dosyaya dokunulmaz.
        /// </summary>
        public static string Kaydet(string kaynakYol)
        {
            using (var kaynak = DosyadanYukle(kaynakYol))
            using (var kucuk = Sigdir(kaynak, MaxKenar, MaxKenar))
            {
                bool png = string.Equals(Path.GetExtension(kaynakYol), ".png", StringComparison.OrdinalIgnoreCase);
                string ad = Guid.NewGuid().ToString("N") + (png ? ".png" : ".jpg");
                string hedef = Path.Combine(Klasor, ad);

                if (png)
                    kucuk.Save(hedef, ImageFormat.Png);       // saydamlık korunur
                else
                    JpegKaydet(kucuk, hedef, 85L);
                return ad;
            }
        }

        /// <summary>Görsel dosyasını siler; yoksa ya da silinemezse sessizce geçer.</summary>
        public static void Sil(string dosyaAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi)) return;
            try
            {
                string yol = TamYol(dosyaAdi);
                if (File.Exists(yol)) File.Delete(yol);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>
        /// Kayıtlı görseli verilen kutuya sığacak şekilde yükler. Dosya yoksa ya da
        /// bozuksa null döner. Dosya kilitlenmez; dönen görseli işiniz bitince Dispose edin.
        /// </summary>
        public static Image Yukle(string dosyaAdi, int genislik, int yukseklik)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi)) return null;
            try
            {
                using (var resim = DosyadanYukle(TamYol(dosyaAdi)))
                    return Sigdir(resim, genislik, yukseklik);
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException ||
                                       ex is OutOfMemoryException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Herhangi bir dosya yolundaki görseli (ör. henüz kaydedilmemiş seçim) yükler.</summary>
        public static Image OnizlemeYukle(string yol, int genislik, int yukseklik)
        {
            try
            {
                using (var resim = DosyadanYukle(yol))
                    return Sigdir(resim, genislik, yukseklik);
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException ||
                                       ex is OutOfMemoryException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }

        // ------------------------------------------------------- Yardımcılar

        private static string TamYol(string dosyaAdi) =>
            Path.Combine(Klasor, Path.GetFileName(dosyaAdi));   // klasör dışına çıkılmasın

        /// <summary>Dosyayı belleğe okuyup görsel açar (Image.FromFile gibi dosyayı kilitlemez).</summary>
        private static Image DosyadanYukle(string yol)
        {
            var bayt = File.ReadAllBytes(yol);
            using (var akis = new MemoryStream(bayt))
            using (var resim = Image.FromStream(akis))
                return new Bitmap(resim);
        }

        /// <summary>En-boy oranını koruyarak kutuya sığdırır (büyütmez).</summary>
        private static Image Sigdir(Image resim, int maxGenislik, int maxYukseklik)
        {
            double oran = Math.Min(1.0, Math.Min((double)maxGenislik / resim.Width,
                                                 (double)maxYukseklik / resim.Height));
            int g = Math.Max(1, (int)Math.Round(resim.Width * oran));
            int y = Math.Max(1, (int)Math.Round(resim.Height * oran));

            var sonuc = new Bitmap(g, y, PixelFormat.Format32bppArgb);
            using (var cizim = Graphics.FromImage(sonuc))
            {
                cizim.InterpolationMode = InterpolationMode.HighQualityBicubic;
                cizim.SmoothingMode = SmoothingMode.HighQuality;
                cizim.PixelOffsetMode = PixelOffsetMode.HighQuality;
                cizim.DrawImage(resim, 0, 0, g, y);
            }
            return sonuc;
        }

        private static void JpegKaydet(Image resim, string hedef, long kalite)
        {
            ImageCodecInfo kodlayici = null;
            foreach (var c in ImageCodecInfo.GetImageEncoders())
                if (c.FormatID == ImageFormat.Jpeg.Guid) kodlayici = c;

            // JPEG saydamlık desteklemez: beyaz zemine çiz
            using (var zemin = new Bitmap(resim.Width, resim.Height, PixelFormat.Format24bppRgb))
            {
                using (var cizim = Graphics.FromImage(zemin))
                {
                    cizim.Clear(Color.White);
                    cizim.DrawImage(resim, 0, 0, resim.Width, resim.Height);
                }

                if (kodlayici == null)
                {
                    zemin.Save(hedef, ImageFormat.Jpeg);
                    return;
                }
                using (var parametreler = new EncoderParameters(1))
                {
                    parametreler.Param[0] = new EncoderParameter(Encoder.Quality, kalite);
                    zemin.Save(hedef, kodlayici, parametreler);
                }
            }
        }
    }
}
