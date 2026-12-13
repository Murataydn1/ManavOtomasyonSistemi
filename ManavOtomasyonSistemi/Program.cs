using System;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanını kur / eksiklerini tamamla (veri silmez). Başka bir
            // bilgisayarda phpMyAdmin'e girmeye gerek kalmaz; WAMP açık olması yeter.
            while (true)
            {
                try
                {
                    VeritabaniKurulum.Hazirla();
                    break;
                }
                catch (Exception ex)
                {
                    var cevap = MessageBox.Show(
                        Veritabani.HataMesaji(ex) + "\n\nSorunu giderdikten sonra Yeniden Dene'ye basın.",
                        "Veritabanı Hazırlanamadı", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    if (cevap != DialogResult.Retry)
                        return;
                }
            }

            // Giriş -> Ana menü. "Oturumu Kapat" denirse tekrar giriş ekranına dönülür.
            while (true)
            {
                using (var giris = new FrmGiris())
                {
                    if (giris.ShowDialog() != DialogResult.OK)
                        return;
                }

                bool oturumKapatildi;
                using (var anaMenu = new FrmAnaMenu())
                {
                    anaMenu.ShowDialog();
                    oturumKapatildi = anaMenu.OturumKapatildi;
                }

                Oturum.Kapat();
                if (!oturumKapatildi)
                    return;
            }
        }
    }
}
