using System;
using System.Data;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Security;
using ManavOtomasyonSistemi.Services;

namespace ManavOtomasyonSistemi
{
    /// <summary>
    /// Kasa ve Raporlar.
    ///  Yönetici: tarih aralığı seçilebilir, tüm kasiyerlerin satışları, Tahmini Net Kâr görünür.
    ///  Kasiyer : "Günlük Kasam" — tarih bugüne sabit, yalnızca kendi satışları, Net Kâr gizli.
    /// (Kısıtlar RaporRepository'nda da uygulanır; ekran yalnızca görünümü ayarlar.)
    /// </summary>
    public partial class FrmRaporlar : Form
    {
        private bool _kasiyer;
        private bool _yukleniyor;

        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            if (!Yetki.Var(Politika.RaporGoruntule))
            {
                MessageBox.Show(Yetki.Mesaj(Politika.RaporGoruntule), "Yetkisiz Erişim",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;

            _kasiyer = !Yetki.Var(Politika.TumRaporlar);
            if (_kasiyer)
                KasiyerKisitlamalariniUygula();
            else
                lblKisitBilgi.Text = "Tüm kasiyerler dahil. Net kâr güncel alış fiyatlarıyla hesaplanır.";

            Listele();
        }

        private void KasiyerKisitlamalariniUygula()
        {
            Text = "Günlük Kasam - " + Oturum.AdSoyad;

            // a) Tarih bugüne sabit, değiştirilemez
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;
            dtpBaslangic.Enabled = false;
            dtpBitis.Enabled = false;

            // b) Tahmini Net Kâr ve başlığı tamamen gizli
            pnlKar.Visible = false;
            lblKarBaslik.Visible = false;
            lblKar.Visible = false;

            // c) Sorgular RaporRepository'nda s.kullanici_id = @kullaniciId ile süzülür
            lblKisitBilgi.Text = "Yalnızca bugün kestiğiniz fişler gösterilir.";
            lblFisler.Text = "Bugünkü fişlerim";
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            if (_kasiyer)
            {
                // Gün değişmişse (ekran gece açık kaldıysa) yeniden bugüne çek
                dtpBaslangic.Value = DateTime.Today;
                dtpBitis.Value = DateTime.Today;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                var ozet = RaporService.KasaOzetiGetir(dtpBaslangic.Value, dtpBitis.Value);
                lblNakit.Text = Bicim.Para(ozet.Nakit);
                lblNakitParaUstu.Text = "Verilen para üstü: " + Bicim.Para(ozet.VerilenParaUstu);
                lblKart.Text = Bicim.Para(ozet.Kart);
                lblCiro.Text = Bicim.Para(ozet.ToplamCiro);
                lblFisSayisi.Text = ozet.FisSayisi.ToString(Bicim.Tr);

                if (ozet.TahminiNetKar.HasValue)
                {
                    lblKar.Text = Bicim.Para(ozet.TahminiNetKar.Value);
                    lblKar.ForeColor = ozet.TahminiNetKar.Value < 0
                        ? System.Drawing.Color.Firebrick
                        : System.Drawing.Color.DarkGoldenrod;
                }

                _yukleniyor = true;
                dgvFisler.DataSource = RaporService.FisleriGetir(dtpBaslangic.Value, dtpBitis.Value);
                FisSutunlariniBicimle();
                dgvFisler.ClearSelection();
                _yukleniyor = false;

                if (dgvFisler.Rows.Count > 0)
                {
                    dgvFisler.Rows[0].Selected = true;   // en son fişin detayını göster
                    dgvFisler.CurrentCell = dgvFisler.Rows[0].Cells[0];
                }
                else
                {
                    dgvFisDetay.DataSource = null;
                    lblFisDetay.Text = "Fiş Detayı";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
                Cursor = Cursors.Default;
            }
        }

        private void FisSutunlariniBicimle()
        {
            var s = dgvFisler.Columns;
            s["Fiş No"].FillWeight = 10;
            s["Fiş No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            s["Tarih"].FillWeight = 22;
            s["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            s["Kasiyer"].FillWeight = 22;
            s["Kasiyer"].Visible = !_kasiyer;           // kasiyer zaten yalnızca kendini görüyor
            s["Ödeme"].FillWeight = 11;
            s["Ödeme"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            s["Toplam"].FillWeight = 18;
            s["Toplam"].DefaultCellStyle.Format = "N2";
            s["Toplam"].DefaultCellStyle.FormatProvider = Bicim.Tr;
            s["Toplam"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Nakit fişlerde alınan tutar ve para üstü; kartlı ve eski fişlerde boş görünür.
            foreach (var ad in new[] { "Alınan", "Para Üstü" })
            {
                s[ad].FillWeight = 15;
                s[ad].DefaultCellStyle.Format = "N2";
                s[ad].DefaultCellStyle.FormatProvider = Bicim.Tr;
                s[ad].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvFisler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dgvFisler.SelectedRows.Count != 1) return;

            uint satisId = Convert.ToUInt32(dgvFisler.SelectedRows[0].Cells["Fiş No"].Value);
            try
            {
                dgvFisDetay.DataSource = RaporService.FisDetayiGetir(satisId);
                lblFisDetay.Text = "Fiş Detayı - No: " + satisId;

                var s = dgvFisDetay.Columns;
                s["Ürün"].FillWeight = 34;
                s["Birim"].FillWeight = 14;
                s["Miktar"].FillWeight = 16;
                s["Miktar"].DefaultCellStyle.Format = "0.###";
                foreach (var ad in new[] { "Miktar", "Birim Fiyat", "Tutar" })
                {
                    s[ad].DefaultCellStyle.FormatProvider = Bicim.Tr;
                    s[ad].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                s["Birim Fiyat"].FillWeight = 18;
                s["Birim Fiyat"].DefaultCellStyle.Format = "N2";
                s["Tutar"].FillWeight = 18;
                s["Tutar"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(Veritabani.HataMesaji(ex), "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
