using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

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

        public FrmUrunYonetimi()
        {
            InitializeComponent();
            dgvUrunler.CellFormatting += dgvUrunler_CellFormatting;
        }

        private void FrmUrunYonetimi_Load(object sender, EventArgs e)
        {
            if (!Oturum.UrunYonetimiAcabilir)
            {
                MessageBox.Show("Bu ekrana yalnızca yönetici ve personel erişebilir.", "Yetkisiz Erişim",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            _personel = !Oturum.YoneticiMi;
            if (_personel)
                PersonelKisitlamalariniUygula();

            cmbBirim.Items.AddRange(UrunDeposu.Birimler);

            try
            {
                cmbKategori.DisplayMember = nameof(Kategori.Ad);
                cmbKategori.ValueMember = nameof(Kategori.Id);
                cmbKategori.DataSource = SatisDeposu.KategorileriGetir();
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
                var tablo = UrunDeposu.Listele();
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

            ButonlariAyarla(urunSecili: false);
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

        private static bool SayiOku(TextBox kutu, out decimal deger)
        {
            string metin = kutu.Text.Trim().Replace('.', ',');
            return decimal.TryParse(metin, NumberStyles.AllowDecimalPoint, Bicim.Tr, out deger);
        }

        /// <summary>Ürün bilgisi ve fiyat alanlarını doğrular.</summary>
        private bool BilgileriOku(out string ad, out uint kategoriId, out string birim,
                                  out decimal alis, out decimal satis)
        {
            ad = txtUrunAdi.Text.Trim();
            kategoriId = 0;
            birim = (string)cmbBirim.SelectedItem;
            alis = satis = 0;

            if (ad.Length == 0)
                return Uyar("Ürün adı boş olamaz.", txtUrunAdi);
            if (cmbKategori.SelectedValue == null)
                return Uyar("Lütfen bir kategori seçin.", cmbKategori);
            kategoriId = (uint)cmbKategori.SelectedValue;
            if (birim == null)
                return Uyar("Lütfen bir birim seçin.", cmbBirim);
            // Personel alış fiyatını görmez ve girmez: 0 kaydedilir, yönetici sonra düzeltir.
            if (!_personel && (!SayiOku(txtAlisFiyati, out alis) || alis < 0 || alis > 99999999.99m))
                return Uyar("Geçerli bir alış fiyatı girin (örnek: 12,50).", txtAlisFiyati);
            // Personel fiyat giremez: ürün 0 fiyatla "Fiyat bekliyor" olarak kaydedilir.
            if (!_personel && (!SayiOku(txtSatisFiyati, out satis) || satis <= 0 || satis > 99999999.99m))
                return Uyar("Geçerli bir satış fiyatı girin (örnek: 19,90).", txtSatisFiyati);

            alis = Math.Round(alis, 2);
            satis = Math.Round(satis, 2);

            if (satis < alis &&
                MessageBox.Show("Satış fiyatı alış fiyatından düşük. Yine de kaydedilsin mi?", "Fiyat Uyarısı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;

            return true;
        }

        /// <summary>Stok kutusunu okur: kg için en fazla 3 ondalık, adet/demet için tam sayı.</summary>
        private bool StokOku(out decimal miktar, bool sifirOlabilir)
        {
            if (!SayiOku(txtStok, out miktar) || miktar < 0 || (!sifirOlabilir && miktar == 0))
                return Uyar(sifirOlabilir ? "Geçerli bir stok miktarı girin." : "Eklenecek miktar 0'dan büyük olmalı.", txtStok);
            if (miktar != Math.Round(miktar, KgMi ? 3 : 0))
                return Uyar(KgMi ? "kg için en fazla 3 ondalık hane girilebilir (örnek: 12,500)."
                                 : "adet / demet için tam sayı girin.", txtStok);
            if (miktar > 9999999.999m)
                return Uyar("Stok miktarı çok büyük.", txtStok);
            return true;
        }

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

            bool eklendi;
            try
            {
                eklendi = UrunDeposu.Ekle(ad, kategoriId, birim, alis, satis, stok);
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }

            if (!eklendi)
            {
                Uyar("'" + ad + "' adında bir ürün zaten var.\n" +
                     "Stok eklemek istiyorsanız listeden o ürünü seçip 'Stoğa Ekle'yi kullanın.", txtUrunAdi);
                return;
            }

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

            if (birim != "kg" && _seciliStok != Math.Truncate(_seciliStok))
            {
                Uyar("Mevcut stok ondalıklı (" + Bicim.Miktar(_seciliStok, true) + ").\n" +
                     "Birimi '" + birim + "' yapmadan önce stoğu tam sayıya getirin.", cmbBirim);
                return;
            }

            uint id = _seciliId.Value;
            try
            {
                if (!UrunDeposu.Guncelle(id, ad, kategoriId, birim, alis, satis))
                {
                    Uyar("'" + ad + "' adında başka bir ürün zaten var.", txtUrunAdi);
                    return;
                }
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }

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
                UrunDeposu.StokEkle(id, miktar);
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
                sonuc = UrunDeposu.Sil(id, out satisSayisi);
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

        private static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void Hata(Exception ex) =>
            MessageBox.Show(Veritabani.HataMesaji(ex), "Veritabanı Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
