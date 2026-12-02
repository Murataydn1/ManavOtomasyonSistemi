using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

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

            // Önce giriş ekranı; başarılı girişte ana form açılır.
            using (var giris = new GirisForm())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;

                var anaForm = new Form1();
                anaForm.Text = "Manav Otomasyon Sistemi - Hoş geldiniz, " + Oturum.AdSoyad + " (" + Oturum.Rol + ")";
                Application.Run(anaForm);
            }
        }
    }
}
