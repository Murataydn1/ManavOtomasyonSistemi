using System;
using System.Data;
using System.Globalization;
using System.Text;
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
    /// Ürün ve stok yönetimi.
    ///  Yönetici: ürün ekler / günceller / siler, stok girişi yapar, alış fiyatını görür.
    ///  Personel: ürünleri listeler, yeni ürünü yalnızca ad / kategori / birim / stok ile
    ///            ekler (fiyat giremez) ve mevcut ürünlere gelen stoğu ekler;
    ///            alış fiyatını göremez, güncelleyemez / silemez.
    ///  Satış fiyatı 0 olan ürün "Fiyat bekliyor" durumundadır ve satış ekranında görünmez;
    ///  yönetici satış fiyatını girip Güncelle'ye basınca satışa çıkar.
    /// </summary>
    public partial class FrmUrunYonetimi : Form
    {
        private DataView _gorunum;
        private uint? _seciliId;          // null => yeni ürün modu
        private decimal _seciliStok;
        private bool _yukleniyor;
        private bool _personel;           // Personel modu

        // Görsel: kayıtlı dosya adı + kaydedilmeyi bekleyen değişiklik
        private string _seciliGorsel;      // veritabanındaki dosya adı (yoksa null)
        private string _yeniGorselKaynak;  // yeni seçilen dosyanın yolu (Ekle/Güncelle'de kopyalanır)
        private bool _gorselKaldir;        // Güncelle'de görsel kaldırılsın mı

        public FrmUrunYonetimi()
        {
            InitializeComponent();
            dgvUrunler.CellFormatting += dgvUrunler_CellFormatting;
            FormClosed += (s, e) => picGorsel.Image?.Dispose();
        }

        private void FrmUrunYonetimi_Load(object sender, EventArgs e)
        {
            if (!Yetki.Var(Politika.UrunYonetimi))
            {
                MessageBox.Show(Yetki.Mesaj(Politika.UrunYonetimi), "Yetkisiz Erişim",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            _personel = !Yetki.Var(Politika.UrunDuzenleme);
            if (_personel)
                PersonelKisitlamalariniUygula();

            cmbBirim.Items.AddRange(UrunService.Birimler);

            try
            {
                cmbKategori.DisplayMember = nameof(Kategori.Ad);
                cmbKategori.ValueMember = nameof(Kategori.Id);
                cmbKategori.DataSource = UrunService.KategorileriGetir();
            }
            catch (Exception ex)
            {
                Hata(ex);
            }

            Listele();
        }

        /// <summary>
        /// Personel: fiyat alanları gizli (alış fiyatını göremez, satış fiyatı giremez);
        /// Güncelle ve Sil hep kapalı. Yeni ürün ekleyebilir ve seçili ürüne stok ekleyebilir.
        /// </summary>
        private void PersonelKisitlamalariniUygula()
        {
            Text = "Ürün ve Stok Yönetimi - Personel";

            lblAlisFiyati.Visible = false;
            txtAlisFiyati.Visible = false;
            lblSatisFiyati.Visible = false;
            txtSatisFiyati.Visible = false;

            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
        }

        /// <summary>
        /// Yeni ürün modunda tüm alanlar açık. Seçili üründe Yönetici her şeyi düzenler;
        /// Personel ürün bilgisi ve fiyatı değiştiremez, yalnızca "Gelen Mal" girer.
        /// </summary>
        private void ButonlariAyarla(bool urunSecili)
        {
            bool bilgiDuzenlenebilir = !urunSecili || !_personel;
            txtUrunAdi.ReadOnly = !bilgiDuzenlenebilir;
            txtSatisFiyati.ReadOnly = !bilgiDuzenlenebilir;
            cmbKategori.Enabled = bilgiDuzenlenebilir;
            cmbBirim.Enabled = bilgiDuzenlenebilir;

            btnEkle.Enabled = !urunSecili;
            btnGuncelle.Enabled = !_personel && urunSecili;
            btnSil.Enabled = !_personel && urunSecili;
            btnStokEkle.Visible = urunSecili;
            txtStok.Enabled = true;

            // Personel yeni ürüne görsel ekleyebilir; mevcut ürünün görselini yalnızca yönetici değiştirir.
            // (Görseli Kaldır düğmesi GorselGoster'de ayarlanır.)
            btnGorselSec.Enabled = bilgiDuzenlenebilir;
        }

        private void FrmUrunYonetimi_Shown(object sender, EventArgs e)
        {
            // DataGridView ilk satırı kendiliğinden seçer; ekran "yeni ürün" modunda açılsın.
            btnYeni_Click(sender, e);
            txtArama.Focus();
        }

        // ============================================================ Liste

        private void Listele(uint? seciliKalacakId = null)
        {
            _yukleniyor = true;
            try
            {
                var tablo = UrunService.Listele();
                if (_personel)
                    tablo.Columns.Remove("Alış Fiyatı");   // maliyet personelin belleğine bile gelmesin
                _gorunum = tablo.DefaultView;
                dgvUrunler.DataSource = _gorunum;
                AramaFiltresiniUygula();
                SutunlariBicimle();

                dgvUrunler.ClearSelection();
                if (seciliKalacakId.HasValue)
                {
                    foreach (DataGridViewRow satir in dgvUrunler.Rows)
                    {
                        if (Convert.ToUInt32(satir.Cells["Ürün ID"].Value) == seciliKalacakId.Value)
                        {
                            satir.Selected = true;
                            dgvUrunler.CurrentCell = satir.Cells["Ürün Adı"];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
            finally
            {
                _yukleniyor = false;
            }

            if (dgvUrunler.SelectedRows.Count == 1)
                SatiriFormaAktar(dgvUrunler.SelectedRows[0]);
            else
                FormuTemizle();
        }

        private void SutunlariBicimle()
        {
            var s = dgvUrunler.Columns;
            s["kategori_id"].Visible = false;
            s["gorsel"].Visible = false;

            s["Ürün ID"].FillWeight = 10;
            s["Ürün ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            s["Ürün Adı"].FillWeight = 30;
            s["Kategori"].FillWeight = 18;
            s["Birim"].FillWeight = 10;
            s["Birim"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (var ad in new[] { "Alış Fiyatı", "Satış Fiyatı" })
            {
                if (!s.Contains(ad)) continue;   // Personel'de alış fiyatı sütunu yok
                s[ad].FillWeight = 16;
                s[ad].DefaultCellStyle.Format = "N2";
                s[ad].DefaultCellStyle.FormatProvider = Bicim.Tr;
                s[ad].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            s["Mevcut Stok"].FillWeight = 16;
            s["Mevcut Stok"].DefaultCellStyle.Format = "0.###";
            s["Mevcut Stok"].DefaultCellStyle.FormatProvider = Bicim.Tr;
            s["Mevcut Stok"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            if (_gorunum == null) return;

            _yukleniyor = true;
            AramaFiltresiniUygula();
            dgvUrunler.ClearSelection();
            _yukleniyor = false;
            FormuTemizle();
        }

        /// <summary>Ürün adına göre anlık filtre (veritabanına gitmeden, DataView üzerinde).</summary>
        private void AramaFiltresiniUygula()
        {
            string arama = txtArama.Text.Trim();
            _gorunum.RowFilter = arama.Length == 0
                ? ""
                : "[Ürün Adı] LIKE '%" + LikeKacis(arama) + "%'";
            int bekleyen = 0;
            foreach (DataRowView r in _gorunum)
                if (Convert.ToDecimal(r["Satış Fiyatı"]) <= 0) bekleyen++;
            lblKayitSayisi.Text = _gorunum.Count + " ürün" +
                                  (bekleyen > 0 ? "  (" + bekleyen + " fiyat bekliyor)" : "");
            lblKayitSayisi.ForeColor = bekleyen > 0 ? System.Drawing.Color.DarkOrange : System.Drawing.Color.DimGray;
        }

        /// <summary>RowFilter LIKE için özel karakterleri kaçırır.</summary>
        private static string LikeKacis(string metin)
        {
            var sb = new StringBuilder();
            foreach (char c in metin)
            {
                if (c == '\'') sb.Append("''");
                else if (c == '[' || c == ']' || c == '*' || c == '%') sb.Append('[').Append(c).Append(']');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private void dgvUrunler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            if (dgvUrunler.SelectedRows.Count == 1)
                SatiriFormaAktar(dgvUrunler.SelectedRows[0]);
        }

        /// <summary>Fiyatı girilmemiş (satış fiyatı 0) ürünleri turuncu ve "Fiyat bekliyor" gösterir.</summary>
        private void dgvUrunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var kayit = (dgvUrunler.Rows[e.RowIndex].DataBoundItem as DataRowView)?.Row;
            if (kayit == null || Convert.ToDecimal(kayit["Satış Fiyatı"]) > 0) return;

            e.CellStyle.BackColor = System.Drawing.Color.FromArgb(255, 236, 204);
            if (dgvUrunler.Columns[e.ColumnIndex].Name == "Satış Fiyatı")
            {
                e.Value = "Fiyat bekliyor";
                e.CellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                e.FormattingApplied = true;
            }
        }

        // ======================================================= Form alanları

        private void SatiriFormaAktar(DataGridViewRow satir)
        {
            var kayit = ((DataRowView)satir.DataBoundItem).Row;

            _seciliId = Convert.ToUInt32(kayit["Ürün ID"]);
            _seciliStok = Convert.ToDecimal(kayit["Mevcut Stok"]);
            string birim = Convert.ToString(kayit["Birim"]);

            txtUrunAdi.Text = Convert.ToString(kayit["Ürün Adı"]);
            cmbKategori.SelectedValue = Convert.ToUInt32(kayit["kategori_id"]);
            cmbBirim.SelectedItem = birim;
            txtAlisFiyati.Text = kayit.Table.Columns.Contains("Alış Fiyatı")
                ? Convert.ToDecimal(kayit["Alış Fiyatı"]).ToString("0.00", Bicim.Tr)
                : "";
            decimal satisFiyati = Convert.ToDecimal(kayit["Satış Fiyatı"]);
            txtSatisFiyati.Text = satisFiyati > 0 ? satisFiyati.ToString("0.00", Bicim.Tr) : "";

            bool fiyatBekliyor = Convert.ToDecimal(kayit["Satış Fiyatı"]) <= 0;
            if (_personel)
                lblMod.Text = "Gelen malı girip 'Stoğa Ekle'ye basın";
            else if (fiyatBekliyor)
                lblMod.Text = "FİYAT BEKLİYOR: satış fiyatı girip Güncelle";
            else
                lblMod.Text = "Seçili ürün düzenleniyor";
            lblMod.ForeColor = !_personel && fiyatBekliyor ? System.Drawing.Color.DarkOrange
                                                           : System.Drawing.Color.ForestGreen;
            lblMevcutStok.Text = "Mevcut stok: " + Bicim.Miktar(_seciliStok, birim == "kg") + " " + birim;
            lblMevcutStok.ForeColor = _seciliStok <= 0 ? System.Drawing.Color.Firebrick : System.Drawing.Color.Black;
            lblMevcutStok.Visible = true;
            lblStok.Text = "Gelen Mal (stoğa eklenecek):";
            txtStok.Clear();

            _seciliGorsel = kayit["gorsel"] as string;   // DBNull -> null
            _yeniGorselKaynak = null;
            _gorselKaldir = false;
            GorselGoster();

            ButonlariAyarla(urunSecili: true);
        }

        private void FormuTemizle()
        {
            _seciliId = null;
            _seciliStok = 0;

            txtUrunAdi.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            cmbBirim.SelectedItem = "kg";
            txtAlisFiyati.Clear();
            txtSatisFiyati.Clear();
            lblMevcutStok.Visible = false;
            lblMod.ForeColor = System.Drawing.Color.ForestGreen;

            txtStok.Text = "0";
            lblMod.Text = _personel ? "Yeni ürün (fiyatı yönetici girecek)" : "Yeni ürün";
            lblStok.Text = "Başlangıç Stok Miktarı:";

            _seciliGorsel = null;
            _yeniGorselKaynak = null;
            _gorselKaldir = false;
            GorselGoster();

            ButonlariAyarla(urunSecili: false);
        }

        // ============================================================ Görsel

        /// <summary>Kayıtlı ya da yeni seçilmiş görseli önizler, durumu yazar.</summary>
        private void GorselGoster()
        {
            var eski = picGorsel.Image;
            picGorsel.Image = null;
            eski?.Dispose();

            int g = picGorsel.Width, y = picGorsel.Height;
            if (_yeniGorselKaynak != null)
            {
                picGorsel.Image = GorselYardimcisi.OnizlemeYukle(_yeniGorselKaynak, g, y);
                lblGorselBilgi.Text = _seciliId.HasValue
                    ? "Yeni görsel seçildi.\nGüncelle'ye basınca kaydedilir."
                    : "Görsel seçildi.\nEkle'ye basınca kaydedilir.";
                lblGorselBilgi.ForeColor = System.Drawing.Color.SteelBlue;
            }
            else if (_gorselKaldir)
            {
                lblGorselBilgi.Text = "Görsel kaldırılacak.\nGüncelle'ye basın.";
                lblGorselBilgi.ForeColor = System.Drawing.Color.Firebrick;
            }
            else if (_seciliGorsel != null)
            {
                picGorsel.Image = GorselYardimcisi.Yukle(_seciliGorsel, g, y);
                lblGorselBilgi.Text = picGorsel.Image != null ? "Kayıtlı görsel" : "Görsel dosyası bulunamadı.";
                lblGorselBilgi.ForeColor = picGorsel.Image != null ? System.Drawing.Color.DimGray
                                                                   : System.Drawing.Color.DarkOrange;
            }
            else
            {
                lblGorselBilgi.Text = "Görsel yok";
                lblGorselBilgi.ForeColor = System.Drawing.Color.DimGray;
            }

            bool duzenlenebilir = !_seciliId.HasValue || !_personel;
            btnGorselKaldir.Enabled = duzenlenebilir &&
                                      (picGorsel.Image != null || _yeniGorselKaynak != null ||
                                       (_seciliGorsel != null && !_gorselKaldir));
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "Ürün Görseli Seç",
                Filter = GorselYardimcisi.DosyaFiltresi,
                Multiselect = false
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (!Goster(UrunValidator.GorselDogrula(dialog.FileName))) return;

                _yeniGorselKaynak = dialog.FileName;
                _gorselKaldir = false;
                GorselGoster();
            }
        }

        /// <summary>Yeni seçim varsa onu geri alır; yoksa kayıtlı görseli kaldırmak üzere işaretler.</summary>
        private void btnGorselKaldir_Click(object sender, EventArgs e)
        {
            if (_yeniGorselKaynak != null)
                _yeniGorselKaynak = null;
            else if (_seciliGorsel != null)
                _gorselKaldir = true;
            GorselGoster();
        }

        private bool KgMi => (string)cmbBirim.SelectedItem == "kg";

        private void cmbBirim_SelectedIndexChanged(object sender, EventArgs e)
        {
            // adet / demet tam sayı olmalı: stok kutusundaki ondalığı at
            if (!KgMi && txtStok.Text.Contains(","))
                txtStok.Text = txtStok.Text.Substring(0, txtStok.Text.IndexOf(','));
        }

        /// <summary>Fiyat ve stok kutuları: sadece rakam ve tek virgül ('.' virgüle çevrilir).</summary>
        private void SayiKutusu_KeyPress(object sender, KeyPressEventArgs e)
        {
            var kutu = (TextBox)sender;
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;

            if (e.KeyChar == ',' || e.KeyChar == '.')
            {
                bool virgulSerbest = kutu != txtStok || KgMi;
                string secimDisi = kutu.Text.Remove(kutu.SelectionStart, kutu.SelectionLength);
                if (virgulSerbest && !secimDisi.Contains(","))
                {
                    if (e.KeyChar == '.')
                    {
                        e.Handled = true;
                        int konum = kutu.SelectionStart;
                        kutu.Text = secimDisi.Insert(konum, ",");
                        kutu.SelectionStart = konum + 1;
                    }
                    return;
                }
            }
            e.Handled = true;
        }

        /// <summary>Ürün bilgisi ve fiyat alanlarını UrunValidator ile doğrular.</summary>
        private bool BilgileriOku(out string ad, out uint kategoriId, out string birim,
                                  out decimal alis, out decimal satis)
        {
            ad = txtUrunAdi.Text.Trim();
            birim = (string)cmbBirim.SelectedItem;
            uint? secilenKategori = cmbKategori.SelectedValue as uint?;
            kategoriId = secilenKategori ?? 0;

            // Personel fiyat görmez ve girmez: ürün 0 fiyatla "Fiyat bekliyor" olarak kaydedilir.
            var sonuc = UrunValidator.BilgileriDogrula(ad, secilenKategori, birim,
                txtAlisFiyati.Text, txtSatisFiyati.Text, fiyatGirilir: !_personel,
                out alis, out satis);
            if (!Goster(sonuc)) return false;

            if (UrunValidator.ZararinaSatis(alis, satis) &&
                MessageBox.Show("Satış fiyatı alış fiyatından düşük. Yine de kaydedilsin mi?", "Fiyat Uyarısı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;

            return true;
        }

        /// <summary>Stok kutusunu okur: kg için en fazla 3 ondalık, adet/demet için tam sayı.</summary>
        private bool StokOku(out decimal miktar, bool sifirOlabilir) =>
            Goster(UrunValidator.StokDogrula(txtStok.Text, (string)cmbBirim.SelectedItem, sifirOlabilir, out miktar));

        // ============================================================ Butonlar

        private void btnYeni_Click(object sender, EventArgs e)
        {
            _yukleniyor = true;
            dgvUrunler.ClearSelection();
            _yukleniyor = false;
            FormuTemizle();
            txtUrunAdi.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!BilgileriOku(out string ad, out uint kategoriId, out string birim,
                              out decimal alis, out decimal satis)) return;
            if (!StokOku(out decimal stok, sifirOlabilir: true)) return;

            IslemSonucu sonuc;
            try
            {
                sonuc = UrunService.Ekle(ad, kategoriId, birim, alis, satis, stok, _yeniGorselKaynak);
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }
            if (!Goster(sonuc)) return;

            Bilgi(_personel
                ? ad + " eklendi.\nYönetici satış fiyatını girene kadar satış ekranında görünmeyecek."
                : ad + " eklendi.");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;
            if (!BilgileriOku(out string ad, out uint kategoriId, out string birim,
                              out decimal alis, out decimal satis)) return;

            uint id = _seciliId.Value;
            IslemSonucu sonuc;
            try
            {
                sonuc = UrunService.Guncelle(id, ad, kategoriId, birim, alis, satis, _seciliStok,
                                             _yeniGorselKaynak, _gorselKaldir);
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }
            if (!Goster(sonuc)) return;

            Bilgi(ad + " güncellendi.");
            Listele(id);
        }

        /// <summary>Gelen malı mevcut stoğun üzerine ekler.</summary>
        private void btnStokEkle_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;
            if (!StokOku(out decimal miktar, sifirOlabilir: false)) return;

            uint id = _seciliId.Value;
            string birim = (string)cmbBirim.SelectedItem;
            bool kg = birim == "kg";

            if (MessageBox.Show(
                    txtUrunAdi.Text.Trim() + " stoğuna " + Bicim.Miktar(miktar, kg) + " " + birim + " eklenecek.\n" +
                    "Yeni stok: " + Bicim.Miktar(_seciliStok + miktar, kg) + " " + birim + "\n\nOnaylıyor musunuz?",
                    "Stok Girişi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UrunService.StokEkle(id, miktar);
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }

            Bilgi("Stok güncellendi.");
            Listele(id);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_seciliId.HasValue) return;

            uint id = _seciliId.Value;
            string ad = txtUrunAdi.Text.Trim();

            if (MessageBox.Show(ad + " ürünü silinsin mi?\nBu işlem geri alınamaz.", "Ürün Sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            UrunSilSonucu sonuc;
            int satisSayisi;
            try
            {
                sonuc = UrunService.Sil(id, out satisSayisi);
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }

            switch (sonuc)
            {
                case UrunSilSonucu.SatisKaydiVar:
                    MessageBox.Show(
                        ad + " silinemez: bu ürün geçmiş satışlarda kullanılmış" +
                        (satisSayisi > 0 ? " (" + satisSayisi + " satış kalemi)" : "") + ".\n\n" +
                        "Ürün silinirse satış raporları bozulur. Ürünü artık satmak istemiyorsanız\n" +
                        "stoğunu 0'da bırakabilirsiniz; satış ekranında stoksuz ürün satılamaz.",
                        "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                case UrunSilSonucu.Bulunamadi:
                    Uyar("Ürün bulunamadı; başka bir kullanıcı silmiş olabilir.", null);
                    break;

                default:
                    Bilgi(ad + " silindi.");
                    break;
            }
            Listele();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ========================================================= Yardımcılar

        /// <summary>Uyarı gösterir, kontrole odaklanır ve false döner (doğrulamada kısa kullanım için).</summary>
        private static bool Uyar(string mesaj, Control odak)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            odak?.Focus();
            return false;
        }

        /// <summary>Başarısız sonucun mesajını gösterip ilgili kutuya odaklanır; başarılıysa true.</summary>
        private bool Goster(IslemSonucu sonuc)
        {
            if (sonuc.Basarili) return true;

            Control odak = null;
            switch (sonuc.Alan)
            {
                case UrunValidator.AlanUrunAdi: odak = txtUrunAdi; break;
                case UrunValidator.AlanKategori: odak = cmbKategori; break;
                case UrunValidator.AlanBirim: odak = cmbBirim; break;
                case UrunValidator.AlanAlisFiyati: odak = txtAlisFiyati; break;
                case UrunValidator.AlanSatisFiyati: odak = txtSatisFiyati; break;
                case UrunValidator.AlanStok: odak = txtStok; break;
                case UrunValidator.AlanGorsel: odak = btnGorselSec; break;
            }
            return Uyar(sonuc.Mesaj, odak);
        }

        private static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void Hata(Exception ex) =>
            MessageBox.Show(Veritabani.HataMesaji(ex), "Veritabanı Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
