using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Services;
using ManavOtomasyonSistemi.Validators;

namespace ManavOtomasyonSistemi
{
    /// <summary>
    /// 3 bölgeli manav satış ekranı:
    ///  SOL  : arama + kategori filtresi + ürün butonları
    ///  ORTA : seçili ürün, miktar (terazi) girişi, tuş takımı, anlık tutar
    ///  SAĞ  : sepet, genel toplam, Nakit / Kart ödeme
    /// </summary>
    public partial class FrmSatis : Form
    {
        private static readonly Color SeciliRenk = Color.ForestGreen;
        private static readonly Color UrunSeciliZemin = Color.FromArgb(198, 239, 206);

        private List<Urun> _urunler = new List<Urun>();
        private uint _seciliKategoriId;               // 0 = Tümü
        private Urun _seciliUrun;
        private Button _virgulTusu;

        // Ürün butonlarındaki küçük görseller (dosya adı -> görsel). Arama/filtrede
        // diskten tekrar okunmasın diye saklanır; ürünler yeniden yüklenince boşaltılır.
        private readonly Dictionary<string, Image> _gorselOnbellek = new Dictionary<string, Image>();
        private const int GorselGenislik = 150;
        private const int GorselYukseklik = 72;

        // Sepet: sütun adları istenen şemayla birebir
        private readonly DataTable _sepet = new DataTable("Sepet");

        public FrmSatis()
        {
            InitializeComponent();
            txtArama.KeyDown += txtArama_KeyDown;
            FormClosed += (s, e) => GorselOnbelleginiBosalt();
        }

        private void FrmSatis_Load(object sender, EventArgs e)
        {
            Text = "Satış - " + Oturum.AdSoyad + " (" + Oturum.Rol + ")";

            TusTakiminiOlustur();
            SepetiHazirla();
            UrunSeciminiTemizle();

            try
            {
                KategoriButonlariniOlustur(SatisService.KategorileriGetir());
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                Hata(ex);
            }

            GenelToplamiGuncelle();
            ActiveControl = txtArama;
        }

        // =================================================== SOL PANEL

        private void KategoriButonlariniOlustur(List<Kategori> kategoriler)
        {
            flpKategoriler.SuspendLayout();
            flpKategoriler.Controls.Clear();

            flpKategoriler.Controls.Add(KategoriButonu(0, "Tümü"));
            foreach (var kategori in kategoriler)
                flpKategoriler.Controls.Add(KategoriButonu(kategori.Id, kategori.Ad));

            flpKategoriler.ResumeLayout();
            KategoriRenkleriniGuncelle();
        }

        private Button KategoriButonu(uint kategoriId, string ad)
        {
            var btn = new Button
            {
                Text = ad,
                Tag = kategoriId,
                Size = new Size(115, 42),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = SeciliRenk;
            btn.Click += (s, e) =>
            {
                _seciliKategoriId = (uint)((Button)s).Tag;
                KategoriRenkleriniGuncelle();
                UrunButonlariniOlustur();
            };
            return btn;
        }

        private void KategoriRenkleriniGuncelle()
        {
            foreach (Button btn in flpKategoriler.Controls)
            {
                bool secili = (uint)btn.Tag == _seciliKategoriId;
                btn.BackColor = secili ? SeciliRenk : Color.White;
                btn.ForeColor = secili ? Color.White : SeciliRenk;
            }
        }

        /// <summary>Ürünleri veritabanından (güncel stokla) yeniden okur ve butonları çizer.</summary>
        private void UrunleriYukle()
        {
            _urunler = SatisService.UrunleriGetir();
            GorselOnbelleginiBosalt();   // görsel değişmiş olabilir

            // Seçili ürün varsa güncel stoklu nesneyle değiştir.
            if (_seciliUrun != null)
            {
                var guncel = _urunler.FirstOrDefault(u => u.Id == _seciliUrun.Id);
                if (guncel != null) UrunSec(guncel);
                else UrunSeciminiTemizle();
            }

            UrunButonlariniOlustur();
        }

        private IEnumerable<Urun> FiltrelenmisUrunler()
        {
            string arama = txtArama.Text.Trim().ToLower(Bicim.Tr);
            return _urunler.Where(u =>
                (_seciliKategoriId == 0 || u.KategoriId == _seciliKategoriId) &&
                (arama.Length == 0 || u.Ad.ToLower(Bicim.Tr).Contains(arama)));
        }

        private void UrunButonlariniOlustur()
        {
            flpUrunler.SuspendLayout();

            // Eski butonları serbest bırak (Dispose, Controls'tan da çıkarır)
            foreach (var eski in flpUrunler.Controls.Cast<Control>().ToList())
                eski.Dispose();

            foreach (var urun in FiltrelenmisUrunler())
            {
                var gorsel = UrunGorseli(urun);
                var btn = new Button
                {
                    Tag = urun,
                    Size = new Size(165, 150),
                    Margin = new Padding(5),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand,
                    Text = urun.Ad + "\n" +
                           Bicim.Para(urun.SatisFiyati) + " / " + urun.Birim + "\n" +
                           "Stok: " + Bicim.Miktar(urun.Stok, urun.OndalikliMi) + " " + urun.Birim
                };
                if (gorsel != null)
                {
                    btn.Image = gorsel;
                    btn.ImageAlign = ContentAlignment.TopCenter;
                    btn.TextImageRelation = TextImageRelation.ImageAboveText;
                    btn.Padding = new Padding(0, 4, 0, 2);
                }
                btn.FlatAppearance.BorderColor = Color.Silver;
                btn.Click += (s, e) => UrunSec((Urun)((Button)s).Tag);
                flpUrunler.Controls.Add(btn);
            }

            if (flpUrunler.Controls.Count == 0)
            {
                flpUrunler.Controls.Add(new Label
                {
                    AutoSize = true,
                    Margin = new Padding(10),
                    ForeColor = Color.DimGray,
                    Text = _urunler.Count == 0 ? "Kayıtlı ürün yok." : "Aramaya uygun ürün bulunamadı."
                });
            }

            flpUrunler.ResumeLayout();
            UrunRenkleriniGuncelle();
        }

        /// <summary>Ürünün buton görseli (önbellekten); görseli yoksa null.</summary>
        private Image UrunGorseli(Urun urun)
        {
            if (string.IsNullOrEmpty(urun.Gorsel)) return null;
            if (!_gorselOnbellek.TryGetValue(urun.Gorsel, out var gorsel))
            {
                gorsel = GorselYardimcisi.Yukle(urun.Gorsel, GorselGenislik, GorselYukseklik);
                _gorselOnbellek[urun.Gorsel] = gorsel;   // bulunamadıysa null saklanır, tekrar denenmez
            }
            return gorsel;
        }

        private void GorselOnbelleginiBosalt()
        {
            // Önce butonlardan ayır, sonra serbest bırak
            foreach (var btn in flpUrunler.Controls.OfType<Button>())
                btn.Image = null;
            foreach (var gorsel in _gorselOnbellek.Values)
                gorsel?.Dispose();
            _gorselOnbellek.Clear();
        }

        private void UrunRenkleriniGuncelle()
        {
            foreach (var btn in flpUrunler.Controls.OfType<Button>())
            {
                var urun = (Urun)btn.Tag;
                bool secili = _seciliUrun != null && urun.Id == _seciliUrun.Id;
                bool stokYok = urun.Stok <= 0;

                btn.BackColor = secili ? UrunSeciliZemin : (stokYok ? Color.Gainsboro : Color.White);
                btn.ForeColor = stokYok ? Color.Firebrick : Color.Black;
                btn.FlatAppearance.BorderSize = secili ? 3 : 1;
                btn.FlatAppearance.BorderColor = secili ? SeciliRenk : Color.Silver;
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            UrunButonlariniOlustur();
        }

        /// <summary>Aramada Enter: tek ürün kaldıysa onu seçip miktara geçer.</summary>
        private void txtArama_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            var bulunanlar = FiltrelenmisUrunler().Take(2).ToList();
            if (bulunanlar.Count == 1)
                UrunSec(bulunanlar[0]);
        }

        // =================================================== ORTA PANEL

        private void UrunSec(Urun urun)
        {
            _seciliUrun = urun;

            lblUrunAdi.Text = urun.Ad;
            lblBirimFiyat.Text = "Birim fiyat: " + Bicim.Para(urun.SatisFiyati) + " / " + urun.Birim;
            lblMiktarBaslik.Text = "Miktar (" + urun.Birim + "):";
            SeciliStokGoster();

            bool ondalikli = urun.OndalikliMi;
            btnKisayol250.Enabled = ondalikli;
            btnKisayol500.Enabled = ondalikli;
            btnKisayol1000.Enabled = ondalikli;
            if (_virgulTusu != null) _virgulTusu.Enabled = ondalikli;

            txtMiktar.Enabled = true;
            btnSepeteEkle.Enabled = true;
            txtMiktar.Text = ondalikli ? "" : "1";
            txtMiktar.Focus();
            txtMiktar.SelectAll();

            TutariGuncelle();
            UrunRenkleriniGuncelle();
        }

        private void UrunSeciminiTemizle()
        {
            _seciliUrun = null;
            lblUrunAdi.Text = "Soldan ürün seçin";
            lblBirimFiyat.Text = "Birim fiyat: -";
            lblStok.Text = "Stok: -";
            lblMiktarBaslik.Text = "Miktar:";
            txtMiktar.Text = "";
            txtMiktar.Enabled = false;
            btnSepeteEkle.Enabled = false;
            TutariGuncelle();
            UrunRenkleriniGuncelle();
        }

        private void SeciliStokGoster()
        {
            if (_seciliUrun == null) return;

            decimal sepette = SepettekiMiktar(_seciliUrun.Id);
            lblStok.Text = "Stok: " + Bicim.Miktar(_seciliUrun.Stok, _seciliUrun.OndalikliMi) + " " + _seciliUrun.Birim +
                           (sepette > 0 ? "   (sepette " + Bicim.Miktar(sepette, _seciliUrun.OndalikliMi) + ")" : "");
            lblStok.ForeColor = _seciliUrun.Stok - sepette <= 0 ? Color.Firebrick : Color.DimGray;
        }

        /// <summary>kg: en fazla 6 tam + 3 ondalık hane (DECIMAL(10,3)); adet/demet: tam sayı.</summary>
        private bool GecerliMiktarMetni(string metin)
        {
            bool ondalikli = _seciliUrun == null || _seciliUrun.OndalikliMi;
            string desen = ondalikli ? @"^\d{0,6}(,\d{0,3})?$" : @"^\d{0,6}$";
            return Regex.IsMatch(metin, desen);
        }

        private bool MiktariOku(out decimal miktar)
        {
            return decimal.TryParse(txtMiktar.Text, NumberStyles.AllowDecimalPoint, Bicim.Tr, out miktar)
                   && miktar > 0;
        }

        private void txtMiktar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;          // Backspace vb.

            char tus = e.KeyChar == '.' ? ',' : e.KeyChar;  // nokta da virgül sayılır
            string yeni = txtMiktar.Text.Remove(txtMiktar.SelectionStart, txtMiktar.SelectionLength)
                                        .Insert(txtMiktar.SelectionStart, tus.ToString());

            if (!GecerliMiktarMetni(yeni))
            {
                e.Handled = true;
                return;
            }

            if (tus != e.KeyChar)
            {
                // '.' yazıldıysa yerine ',' koy
                e.Handled = true;
                int konum = txtMiktar.SelectionStart;
                txtMiktar.Text = yeni;
                txtMiktar.SelectionStart = konum + 1;
            }
        }

        private void txtMiktar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SepeteEkle();
            }
        }

        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {
            TutariGuncelle();
        }

        private void TutariGuncelle()
        {
            decimal tutar = 0;
            if (_seciliUrun != null && MiktariOku(out decimal miktar))
                tutar = Math.Round(miktar * _seciliUrun.SatisFiyati, 2, MidpointRounding.AwayFromZero);

            lblTutar.Text = "Tutar: " + Bicim.Para(tutar);
        }

        private void btnKisayol_Click(object sender, EventArgs e)
        {
            if (_seciliUrun == null) return;
            txtMiktar.Text = (string)((Button)sender).Tag;
            txtMiktar.Focus();
            txtMiktar.SelectionStart = txtMiktar.Text.Length;
        }

        /// <summary>Dokunmatik / fare için 0-9, virgül ve Sil tuşları.</summary>
        private void TusTakiminiOlustur()
        {
            string[] tuslar = { "7", "8", "9", "4", "5", "6", "1", "2", "3", ",", "0", "Sil" };

            tlpTusTakimi.SuspendLayout();
            for (int i = 0; i < tuslar.Length; i++)
            {
                string tus = tuslar[i];
                var btn = new Button
                {
                    Text = tus,
                    Tag = tus,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3),
                    Font = new Font("Segoe UI", tus == "Sil" ? 14F : 20F, FontStyle.Bold),
                    BackColor = tus == "Sil" ? Color.MistyRose : Color.White,
                    FlatStyle = FlatStyle.Flat,
                    TabStop = false,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.Silver;
                btn.Click += TusTakimi_Click;
                if (tus == ",") _virgulTusu = btn;

                tlpTusTakimi.Controls.Add(btn, i % 3, i / 3);
            }
            tlpTusTakimi.ResumeLayout();
        }

        private void TusTakimi_Click(object sender, EventArgs e)
        {
            if (_seciliUrun == null) return;

            string tus = (string)((Button)sender).Tag;
            string metin = txtMiktar.Text;

            if (tus == "Sil")
            {
                if (metin.Length > 0)
                    txtMiktar.Text = metin.Substring(0, metin.Length - 1);
            }
            else
            {
                // Seçili ürün yeni seçildiyse ve metin tamamen seçiliyse üzerine yaz.
                string yeni = txtMiktar.SelectionLength == metin.Length ? tus : metin + tus;
                if (GecerliMiktarMetni(yeni))
                    txtMiktar.Text = yeni;
            }

            txtMiktar.Focus();
            txtMiktar.SelectionStart = txtMiktar.Text.Length;
            txtMiktar.SelectionLength = 0;
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            SepeteEkle();
        }

        private void SepeteEkle()
        {
            decimal sepette = _seciliUrun == null ? 0 : SepettekiMiktar(_seciliUrun.Id);
            var sonuc = SatisValidator.SepeteEklemeDogrula(_seciliUrun, txtMiktar.Text, sepette,
                                                           out decimal miktar);
            if (!sonuc.Basarili)
            {
                Uyar(sonuc.Mesaj);
                if (sonuc.Alan == SatisValidator.AlanMiktar)
                {
                    txtMiktar.Focus();
                    txtMiktar.SelectAll();
                }
                return;
            }

            // Aynı ürün sepette varsa satırı güncelle, yoksa yeni satır aç.
            DataRow satir = SepetSatiri(_seciliUrun.Id);
            if (satir == null)
            {
                satir = _sepet.NewRow();
                satir["urun_id"] = _seciliUrun.Id;
                satir["urun_adi"] = _seciliUrun.Ad;
                satir["birim"] = _seciliUrun.Birim;
                satir["miktar"] = miktar;
                satir["birim_fiyat"] = _seciliUrun.SatisFiyati;
                _sepet.Rows.Add(satir);
            }
            else
            {
                satir["miktar"] = (decimal)satir["miktar"] + miktar;
            }
            satir["ara_toplam"] = Math.Round((decimal)satir["miktar"] * (decimal)satir["birim_fiyat"],
                                             2, MidpointRounding.AwayFromZero);

            SepetSatiriniSec(_seciliUrun.Id);
            GenelToplamiGuncelle();
            SeciliStokGoster();

            txtMiktar.Text = _seciliUrun.OndalikliMi ? "" : "1";
            txtMiktar.Focus();
            txtMiktar.SelectAll();
        }

        // =================================================== SAĞ PANEL

        private void SepetiHazirla()
        {
            _sepet.Columns.Add("urun_id", typeof(uint));
            _sepet.Columns.Add("urun_adi", typeof(string));
            _sepet.Columns.Add("birim", typeof(string));
            _sepet.Columns.Add("miktar", typeof(decimal));
            _sepet.Columns.Add("birim_fiyat", typeof(decimal));
            _sepet.Columns.Add("ara_toplam", typeof(decimal));

            dgvSepet.AutoGenerateColumns = true;
            dgvSepet.DataSource = _sepet;

            SutunAyarla("urun_id", "Kod", 8, null, DataGridViewContentAlignment.MiddleCenter);
            SutunAyarla("urun_adi", "Ürün", 30, null, DataGridViewContentAlignment.MiddleLeft);
            SutunAyarla("birim", "Birim", 10, null, DataGridViewContentAlignment.MiddleCenter);
            SutunAyarla("miktar", "Miktar", 14, "0.###", DataGridViewContentAlignment.MiddleRight);
            SutunAyarla("birim_fiyat", "Birim Fiyat", 18, "N2", DataGridViewContentAlignment.MiddleRight);
            SutunAyarla("ara_toplam", "Ara Toplam", 20, "N2", DataGridViewContentAlignment.MiddleRight);

            dgvSepet.Columns["ara_toplam"].DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (DataGridViewColumn sutun in dgvSepet.Columns)
                sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void SutunAyarla(string ad, string baslik, float agirlik, string format,
                                 DataGridViewContentAlignment hizalama)
        {
            var sutun = dgvSepet.Columns[ad];
            sutun.HeaderText = baslik;
            sutun.FillWeight = agirlik;
            sutun.DefaultCellStyle.Alignment = hizalama;
            sutun.DefaultCellStyle.FormatProvider = Bicim.Tr;
            if (format != null) sutun.DefaultCellStyle.Format = format;
        }

        private DataRow SepetSatiri(uint urunId) =>
            _sepet.Rows.Cast<DataRow>().FirstOrDefault(r => (uint)r["urun_id"] == urunId);

        private decimal SepettekiMiktar(uint urunId)
        {
            var satir = SepetSatiri(urunId);
            return satir == null ? 0 : (decimal)satir["miktar"];
        }

        private void SepetSatiriniSec(uint urunId)
        {
            foreach (DataGridViewRow satir in dgvSepet.Rows)
            {
                if ((uint)satir.Cells["urun_id"].Value == urunId)
                {
                    satir.Selected = true;
                    dgvSepet.CurrentCell = satir.Cells["urun_adi"];
                    return;
                }
            }
        }

        private decimal GenelToplam() =>
            _sepet.Rows.Cast<DataRow>().Sum(r => (decimal)r["ara_toplam"]);

        private void GenelToplamiGuncelle()
        {
            lblGenelToplam.Text = "TOPLAM: " + Bicim.Para(GenelToplam());
            bool dolu = _sepet.Rows.Count > 0;
            btnNakit.Enabled = dolu;
            btnKart.Enabled = dolu;
            btnSatirSil.Enabled = dolu;
            btnSepetiTemizle.Enabled = dolu;
        }

        private void btnSatirSil_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null)
            {
                Uyar("Çıkarmak için sepetten bir satır seçin.");
                return;
            }

            var satir = ((DataRowView)dgvSepet.CurrentRow.DataBoundItem).Row;
            _sepet.Rows.Remove(satir);
            GenelToplamiGuncelle();
            SeciliStokGoster();
        }

        private void btnSepetiTemizle_Click(object sender, EventArgs e)
        {
            if (_sepet.Rows.Count == 0) return;

            if (MessageBox.Show("Sepetteki tüm ürünler silinsin mi?", "Sepeti Temizle",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            _sepet.Clear();
            GenelToplamiGuncelle();
            SeciliStokGoster();
        }

        /// <summary>Nakit ve Kart butonları: Tag = "Nakit" / "Kart" (odeme_turu).</summary>
        private void btnOdeme_Click(object sender, EventArgs e)
        {
            if (_sepet.Rows.Count == 0)
            {
                Uyar("Sepet boş.");
                return;
            }

            string odemeTuru = (string)((Button)sender).Tag;
            decimal toplam = GenelToplam();

            // Nakitte alınan tutar ve para üstü pencerede hesaplanır (pencere onay yerine de geçer).
            decimal? alinan = null, paraUstu = null;
            if (odemeTuru == "Nakit")
            {
                using (var nakit = new FrmNakitOdeme(toplam))
                {
                    if (nakit.ShowDialog(this) != DialogResult.OK)
                        return;
                    alinan = nakit.AlinanTutar;
                    paraUstu = nakit.ParaUstu;
                }
            }
            else if (MessageBox.Show(
                    "Toplam " + Bicim.Para(toplam) + " " + odemeTuru.ToUpper(Bicim.Tr) +
                    " olarak tahsil edilsin mi?",
                    "Ödeme - " + odemeTuru, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes)
                return;

            var kalemler = _sepet.Rows.Cast<DataRow>().Select(r => new SepetKalemi
            {
                UrunId = (uint)r["urun_id"],
                UrunAdi = (string)r["urun_adi"],
                Miktar = (decimal)r["miktar"],
                BirimFiyat = (decimal)r["birim_fiyat"]
            }).ToList();

            uint satisId;
            Cursor = Cursors.WaitCursor;
            try
            {
                satisId = SatisService.SatisYap(kalemler, odemeTuru, alinan);
            }
            catch (StokYetersizException ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show("Satış yapılamadı, stok yetersiz:\n\n" + string.Join("\n", ex.Eksikler) +
                                "\n\nSepetteki miktarları düzeltip tekrar deneyin.",
                    "Stok Yetersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                StoklariYenile();
                return;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                Hata(ex);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            MessageBox.Show(
                "Satış tamamlandı.\n\n" +
                "Fiş No: " + satisId + "\n" +
                "Ödeme: " + odemeTuru + "\n" +
                "Toplam: " + Bicim.Para(toplam) +
                (alinan.HasValue
                    ? "\nAlınan: " + Bicim.Para(alinan.Value) +
                      "\n\nPARA ÜSTÜ: " + Bicim.Para(paraUstu.Value)
                    : ""),
                "Satış Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _sepet.Clear();
            GenelToplamiGuncelle();
            StoklariYenile();
            txtArama.Clear();
            txtArama.Focus();
        }

        private void StoklariYenile()
        {
            try
            {
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        // =================================================== Yardımcılar

        private static void Uyar(string mesaj) =>
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void Hata(Exception ex) =>
            MessageBox.Show(Veritabani.HataMesaji(ex), "Veritabanı Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
