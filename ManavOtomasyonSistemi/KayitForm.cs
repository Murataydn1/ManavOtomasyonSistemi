using System;
using System.Windows.Forms;

namespace ManavOtomasyonSistemi
{
    public partial class KayitForm : Form
    {
        /// <summary>Kayıt başarılı olursa giriş ekranına doldurulacak kullanıcı adı.</summary>
        public string KayitOlanKullaniciAdi { get; private set; }

        public KayitForm()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (adSoyad.Length == 0 || kullaniciAdi.Length == 0 || sifre.Length == 0)
            {
                Uyar("Lütfen tüm alanları doldurun.");
                return;
            }
            if (kullaniciAdi.Length < 3 || kullaniciAdi.Contains("|") || kullaniciAdi.Contains(" "))
            {
                Uyar("Kullanıcı adı en az 3 karakter olmalı, boşluk ve '|' içermemeli.");
                return;
            }
            if (sifre.Length < 6)
            {
                Uyar("Şifre en az 6 karakter olmalıdır.");
                return;
            }
            if (sifre != sifreTekrar)
            {
                Uyar("Şifreler eşleşmiyor.");
                txtSifreTekrar.Clear();
                txtSifreTekrar.Focus();
                return;
            }

            bool eklendi;
            Cursor = Cursors.WaitCursor;
            try
            {
                eklendi = KullaniciDeposu.KayitOl(kullaniciAdi, adSoyad, sifre);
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

            if (!eklendi)
            {
                Uyar("Bu kullanıcı adı zaten alınmış.");
                txtKullaniciAdi.Focus();
                return;
            }

            MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Kayıt",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            KayitOlanKullaniciAdi = kullaniciAdi;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
