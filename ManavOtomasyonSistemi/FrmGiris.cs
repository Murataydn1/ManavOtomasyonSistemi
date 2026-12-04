using System;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Services;

namespace ManavOtomasyonSistemi
{
    /// <summary>
    /// Giriş ekranı. Dışarıdan kayıt yoktur; hesapları yalnızca yönetici
    /// "Kullanıcı Yönetimi" ekranından açar.
    /// </summary>
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi.Length == 0 || sifre.Length == 0)
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GirisSonucu sonuc;
            Cursor = Cursors.WaitCursor;
            try
            {
                sonuc = KullaniciService.GirisYap(kullaniciAdi, sifre);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            switch (sonuc)
            {
                case GirisSonucu.HataliBilgi:
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSifre.Clear();
                    txtSifre.Focus();
                    return;

                case GirisSonucu.HesapPasif:
                    MessageBox.Show("Hesabınız pasif durumda. Lütfen yöneticinize başvurun.",
                        "Giriş Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSifre.Clear();
                    return;

                case GirisSonucu.YetkiYok:
                    MessageBox.Show("Hesabınızın yetkileri kaldırılmış. Lütfen yöneticinize başvurun.",
                        "Giriş Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSifre.Clear();
                    return;
            }

            // Oturum KullaniciService.GirisYap içinde başlatıldı.
            DialogResult = DialogResult.OK;
            Close();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }
    }
}
