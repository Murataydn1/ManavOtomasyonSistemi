using System;
using System.Windows.Forms;

namespace ManavOtomasyonSistemi
{
    /// <summary>
    /// Yalnızca yöneticinin açabildiği kullanıcı yönetimi ekranı.
    /// Kullanıcı ekler, günceller; silmek yerine Pasif / Aktif yapar.
    /// </summary>
    public partial class FrmKullaniciYonetimi : Form
    {
        private uint? _seciliId;          // null => yeni kayıt modu
        private string _seciliRol;
        private bool _seciliAktif;
        private bool _yukleniyor;

        public FrmKullaniciYonetimi()
        {
            InitializeComponent();
        }

        private void FrmKullaniciYonetimi_Load(object sender, EventArgs e)
        {
            // Menüde buton gizli olsa da ekran doğrudan açılırsa diye ikinci kontrol.
            if (!Oturum.YoneticiMi)
            {
                MessageBox.Show("Bu ekrana yalnızca yönetici erişebilir.", "Yetkisiz Erişim",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            cmbRol.Items.AddRange(Roller.Tumu);
            Listele();
            FormuTemizle();
        }

        private void FrmKullaniciYonetimi_Shown(object sender, EventArgs e)
        {
            // DataGridView form gösterilirken ilk satırı kendiliğinden seçer;
            // ekran "yeni kullanıcı" modunda açılsın.
            btnYeni_Click(sender, e);
        }

        // --------------------------------------------------------- Liste

        private void Listele(uint? seciliKalacakId = null)
        {
            _yukleniyor = true;
            try
            {
                dgvKullanicilar.DataSource = KullaniciDeposu.Listele(chkPasifleriGoster.Checked);
                dgvKullanicilar.Columns["ID"].Width = 50;
                dgvKullanicilar.ClearSelection();

                if (seciliKalacakId.HasValue)
                {
                    foreach (DataGridViewRow satir in dgvKullanicilar.Rows)
                    {
                        if (Convert.ToUInt32(satir.Cells["ID"].Value) == seciliKalacakId.Value)
                        {
                            satir.Selected = true;
                            dgvKullanicilar.CurrentCell = satir.Cells["Kullanıcı Adı"];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
            }

            if (dgvKullanicilar.SelectedRows.Count == 1)
                SatiriFormaAktar(dgvKullanicilar.SelectedRows[0]);
            else
                FormuTemizle();
        }

        private void chkPasifleriGoster_CheckedChanged(object sender, EventArgs e)
        {
            Listele(_seciliId);
        }

        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;

            if (dgvKullanicilar.SelectedRows.Count == 1)
                SatiriFormaAktar(dgvKullanicilar.SelectedRows[0]);
        }

        private void SatiriFormaAktar(DataGridViewRow satir)
        {
            _seciliId = Convert.ToUInt32(satir.Cells["ID"].Value);
            _seciliRol = Convert.ToString(satir.Cells["Rol"].Value);
            _seciliAktif = Convert.ToString(satir.Cells["Durum"].Value) == "Aktif";

            txtKullaniciAdi.Text = Convert.ToString(satir.Cells["Kullanıcı Adı"].Value);
            txtAdSoyad.Text = Convert.ToString(satir.Cells["Ad Soyad"].Value);
            txtSifre.Clear();
            bool yetkisiz = _seciliRol == Roller.Yetkisiz;
            if (yetkisiz)
                cmbRol.SelectedIndex = -1;   // yeniden yetki vermek için rol seçilmeli
            else
                cmbRol.SelectedItem = Roller.YoneticiMi(_seciliRol) ? Roller.Yonetici : _seciliRol;

            lblMod.Text = "Seçili kullanıcı düzenleniyor";
            lblSifreBilgi.Visible = true;
            btnEkle.Enabled = false;
            btnGuncelle.Enabled = true;
            btnDurum.Enabled = true;
            btnDurum.Text = _seciliAktif ? "Pasif Yap" : "Aktif Yap";
            btnYetkiSil.Enabled = !yetkisiz;
            btnKisiSil.Enabled = true;
            if (yetkisiz)
                lblMod.Text = "Yetkileri silinmiş - yeni rol seçip Güncelleyin";
        }

        private void FormuTemizle()
        {
            _seciliId = null;
            _seciliRol = null;
            _seciliAktif = false;

            txtKullaniciAdi.Clear();
            txtAdSoyad.Clear();
            txtSifre.Clear();
            cmbRol.SelectedItem = Roller.Kasiyer;

            lblMod.Text = "Yeni kullanıcı";
            lblSifreBilgi.Visible = false;
            btnEkle.Enabled = true;
            btnGuncelle.Enabled = false;
            btnDurum.Enabled = false;
            btnDurum.Text = "Pasif Yap";
            btnYetkiSil.Enabled = false;
            btnKisiSil.Enabled = false;
        }

        // ------------------------------------------------------- Butonlar

        private void btnYeni_Click(object sender, EventArgs e)
        {
            _yukleniyor = true;
            dgvKullanicilar.ClearSelection();
            _yukleniyor = false;
            FormuTemizle();
            txtAdSoyad.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula(sifreZorunlu: true)) return;

            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            bool eklendi;
            try
            {
                eklendi = KullaniciDeposu.Ekle(kullaniciAdi, txtAdSoyad.Text.Trim(),
                    txtSifre.Text, (string)cmbRol.SelectedItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!eklendi)
            {
                Uyar("Bu kullanıcı adı zaten kullanılıyor (pasif bir hesap da olabilir).");
                txtKullaniciAdi.Focus();
                return;
            }

            Bilgi("Kullanıcı eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;
            if (!Dogrula(sifreZorunlu: false)) return;

            uint id = _seciliId.Value;
            string yeniRol = (string)cmbRol.SelectedItem;
            bool yoneticilikKalkiyor = Roller.YoneticiMi(_seciliRol) && !Roller.YoneticiMi(yeniRol);

            try
            {
                if (yoneticilikKalkiyor)
                {
                    if (id == Oturum.KullaniciId)
                    {
                        Uyar("Kendi yönetici yetkinizi kaldıramazsınız.");
                        return;
                    }
                    if (_seciliAktif && KullaniciDeposu.DigerAktifYoneticiSayisi(id) == 0)
                    {
                        Uyar("Sistemde en az bir aktif yönetici kalmalıdır.");
                        return;
                    }
                }

                string kullaniciAdi = txtKullaniciAdi.Text.Trim();
                string adSoyad = txtAdSoyad.Text.Trim();

                if (!KullaniciDeposu.Guncelle(id, kullaniciAdi, adSoyad, yeniRol, txtSifre.Text))
                {
                    Uyar("Bu kullanıcı adı başka bir hesapta kullanılıyor.");
                    txtKullaniciAdi.Focus();
                    return;
                }

                // Yönetici kendi bilgisini değiştirdiyse oturumu da güncelle.
                if (id == Oturum.KullaniciId)
                {
                    Oturum.Baslat(new Kullanici
                    {
                        Id = id,
                        KullaniciAdi = kullaniciAdi,
                        AdSoyad = adSoyad,
                        Rol = yeniRol,
                        AktifMi = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Bilgi("Kullanıcı güncellendi.");
            Listele(id);
        }

        /// <summary>Silme yok: seçili kullanıcıyı Pasif yapar (ya da tekrar Aktif).</summary>
        private void btnDurum_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;

            uint id = _seciliId.Value;
            bool yeniDurum = !_seciliAktif;
            string ad = txtAdSoyad.Text.Trim();

            if (yeniDurum && _seciliRol == Roller.Yetkisiz)
            {
                Uyar("Bu kullanıcının yetkileri silinmiş.\n" +
                     "Aktif yapmadan önce bir rol seçip Güncelle'ye basın.");
                cmbRol.Focus();
                return;
            }

            try
            {
                if (!yeniDurum)
                {
                    if (id == Oturum.KullaniciId)
                    {
                        Uyar("Kendi hesabınızı pasif yapamazsınız.");
                        return;
                    }
                    if (Roller.YoneticiMi(_seciliRol) && KullaniciDeposu.DigerAktifYoneticiSayisi(id) == 0)
                    {
                        Uyar("Sistemde en az bir aktif yönetici kalmalıdır.");
                        return;
                    }

                    var onay = MessageBox.Show(
                        ad + " adlı kullanıcı pasif yapılacak ve artık giriş yapamayacak.\n" +
                        "Kayıt silinmez, istediğiniz zaman tekrar aktif yapabilirsiniz.\n\nDevam edilsin mi?",
                        "Pasif Yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes) return;
                }

                KullaniciDeposu.DurumDegistir(id, yeniDurum);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Bilgi(ad + (yeniDurum ? " tekrar aktif yapıldı." : " pasif yapıldı."));

            // Pasifler listede gösterilmiyorsa kayıt listeden düşer.
            if (!yeniDurum && !chkPasifleriGoster.Checked)
                Listele();
            else
                Listele(id);
        }

        /// <summary>
        /// Kişiyi silmez: tüm yetkilerini kaldırır (rol = 'Yetkisiz', pasif).
        /// Kayıt ve geçmiş satışları durur; yönetici sonradan yeniden rol verebilir.
        /// </summary>
        private void btnYetkiSil_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;

            uint id = _seciliId.Value;
            string ad = txtAdSoyad.Text.Trim();

            try
            {
                if (id == Oturum.KullaniciId)
                {
                    Uyar("Kendi yetkilerinizi silemezsiniz.");
                    return;
                }
                if (Roller.YoneticiMi(_seciliRol) && _seciliAktif &&
                    KullaniciDeposu.DigerAktifYoneticiSayisi(id) == 0)
                {
                    Uyar("Sistemde en az bir aktif yönetici kalmalıdır.");
                    return;
                }

                var onay = MessageBox.Show(
                    ad + " adlı kullanıcının tüm yetkileri silinecek ve giriş yapamayacak.\n" +
                    "Kişinin kaydı silinmez; geçmiş satışları korunur.\n\nDevam edilsin mi?",
                    "Yetkileri Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (onay != DialogResult.Yes) return;

                KullaniciDeposu.YetkileriSil(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Bilgi(ad + " adlı kullanıcının yetkileri silindi.");
            if (chkPasifleriGoster.Checked)
                Listele(id);
            else
                Listele();
        }

        /// <summary>Kişiyi veritabanından kalıcı olarak siler (geri alınamaz).</summary>
        private void btnKisiSil_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;

            uint id = _seciliId.Value;
            string ad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();

            try
            {
                if (id == Oturum.KullaniciId)
                {
                    Uyar("Kendi hesabınızı silemezsiniz.");
                    return;
                }
                if (Roller.YoneticiMi(_seciliRol) && _seciliAktif &&
                    KullaniciDeposu.DigerAktifYoneticiSayisi(id) == 0)
                {
                    Uyar("Sistemde en az bir aktif yönetici kalmalıdır.");
                    return;
                }

                var onay = MessageBox.Show(
                    ad + " (" + kullaniciAdi + ") adlı kullanıcı KALICI OLARAK silinecek.\n" +
                    "Bu işlem geri alınamaz. Geçmiş satışlar silinmez, ancak satışı\n" +
                    "yapan kişi bilgisi boş görünür.\n\n" +
                    "Yalnızca giriş yapmasını engellemek istiyorsanız 'Pasif Yap' ya da\n" +
                    "'Yetkilerini Sil' kullanın.\n\nKişi silinsin mi?",
                    "Kişiyi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (onay != DialogResult.Yes) return;

                KullaniciDeposu.Sil(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Silme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Bilgi(ad + " adlı kullanıcı silindi.");
            Listele();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------------------------------------------------- Yardımcılar

        private bool Dogrula(bool sifreZorunlu)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (adSoyad.Length == 0 || kullaniciAdi.Length == 0)
            {
                Uyar("Ad soyad ve kullanıcı adı boş olamaz.");
                return false;
            }
            if (kullaniciAdi.Length < 3 || kullaniciAdi.Contains(" "))
            {
                Uyar("Kullanıcı adı en az 3 karakter olmalı ve boşluk içermemeli.");
                txtKullaniciAdi.Focus();
                return false;
            }
            if (sifreZorunlu && sifre.Length == 0)
            {
                Uyar("Yeni kullanıcı için şifre girin.");
                txtSifre.Focus();
                return false;
            }
            if (sifre.Length > 0 && sifre.Length < 6)
            {
                Uyar("Şifre en az 6 karakter olmalıdır.");
                txtSifre.Focus();
                return false;
            }
            if (cmbRol.SelectedItem == null)
            {
                Uyar("Lütfen bir rol seçin.");
                return false;
            }
            return true;
        }

        private static void Uyar(string mesaj) =>
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
