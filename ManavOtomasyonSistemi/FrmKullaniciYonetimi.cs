using System;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Security;
using ManavOtomasyonSistemi.Services;
using ManavOtomasyonSistemi.Validators;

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
            if (!Yetki.Var(Politika.KullaniciYonetimi))
            {
                MessageBox.Show(Yetki.Mesaj(Politika.KullaniciYonetimi), "Yetkisiz Erişim",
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
                dgvKullanicilar.DataSource = KullaniciService.Listele(chkPasifleriGoster.Checked);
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
            IslemSonucu sonuc;
            try
            {
                sonuc = KullaniciService.Ekle(txtAdSoyad.Text, txtKullaniciAdi.Text,
                    txtSifre.Text, (string)cmbRol.SelectedItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Goster(sonuc)) return;

            Bilgi("Kullanıcı eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;

            uint id = _seciliId.Value;
            IslemSonucu sonuc;
            try
            {
                sonuc = KullaniciService.Guncelle(id, _seciliRol, _seciliAktif,
                    txtAdSoyad.Text, txtKullaniciAdi.Text, (string)cmbRol.SelectedItem, txtSifre.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Goster(sonuc)) return;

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

            try
            {
                if (!Goster(KullaniciService.DurumDegisikligiKontrol(id, _seciliRol, yeniDurum))) return;

                if (!yeniDurum)
                {
                    var onay = MessageBox.Show(
                        ad + " adlı kullanıcı pasif yapılacak ve artık giriş yapamayacak.\n" +
                        "Kayıt silinmez, istediğiniz zaman tekrar aktif yapabilirsiniz.\n\nDevam edilsin mi?",
                        "Pasif Yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes) return;
                }

                if (!Goster(KullaniciService.DurumDegistir(id, _seciliRol, yeniDurum))) return;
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
                if (!Goster(KullaniciService.YetkiSilmeKontrol(id, _seciliRol, _seciliAktif))) return;

                var onay = MessageBox.Show(
                    ad + " adlı kullanıcının tüm yetkileri silinecek ve giriş yapamayacak.\n" +
                    "Kişinin kaydı silinmez; geçmiş satışları korunur.\n\nDevam edilsin mi?",
                    "Yetkileri Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (onay != DialogResult.Yes) return;

                if (!Goster(KullaniciService.YetkileriSil(id, _seciliRol, _seciliAktif))) return;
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
                if (!Goster(KullaniciService.SilmeKontrol(id, _seciliRol, _seciliAktif))) return;

                var onay = MessageBox.Show(
                    ad + " (" + kullaniciAdi + ") adlı kullanıcı KALICI OLARAK silinecek.\n" +
                    "Bu işlem geri alınamaz. Geçmiş satışlar silinmez, ancak satışı\n" +
                    "yapan kişi bilgisi boş görünür.\n\n" +
                    "Yalnızca giriş yapmasını engellemek istiyorsanız 'Pasif Yap' ya da\n" +
                    "'Yetkilerini Sil' kullanın.\n\nKişi silinsin mi?",
                    "Kişiyi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (onay != DialogResult.Yes) return;

                if (!Goster(KullaniciService.Sil(id, _seciliRol, _seciliAktif))) return;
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

        /// <summary>
        /// Başarısız sonucun mesajını gösterir ve ilgili kutuya odaklanır.
        /// Sonuç başarılıysa true döner.
        /// </summary>
        private bool Goster(IslemSonucu sonuc)
        {
            if (sonuc.Basarili) return true;

            Uyar(sonuc.Mesaj);
            switch (sonuc.Alan)
            {
                case KullaniciValidator.AlanAdSoyad: txtAdSoyad.Focus(); break;
                case KullaniciValidator.AlanKullaniciAdi: txtKullaniciAdi.Focus(); break;
                case KullaniciValidator.AlanSifre: txtSifre.Focus(); break;
                case KullaniciValidator.AlanRol: cmbRol.Focus(); break;
            }
            return false;
        }

        private static void Uyar(string mesaj) =>
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
