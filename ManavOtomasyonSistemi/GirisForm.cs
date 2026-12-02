using System;
using System.Windows.Forms;

namespace ManavOtomasyonSistemi
{
    public partial class GirisForm : Form
    {
        public GirisForm()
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

            Kullanici kullanici;
            Cursor = Cursors.WaitCursor;
            try
            {
                kullanici = KullaniciDeposu.GirisYap(kullaniciAdi, sifre);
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

            if (kullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSifre.Clear();
                txtSifre.Focus();
                return;
            }

            Oturum.Baslat(kullanici);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void lnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var kayitForm = new KayitForm())
            {
                if (kayitForm.ShowDialog(this) == DialogResult.OK)
                {
                    txtKullaniciAdi.Text = kayitForm.KayitOlanKullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }
    }
}
