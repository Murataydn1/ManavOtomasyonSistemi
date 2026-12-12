using System;
using System.Drawing;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Services;
using ManavOtomasyonSistemi.Validators;

namespace ManavOtomasyonSistemi
{
    /// <summary>
    /// Nakit ödeme penceresi: kasiyer müşteriden alınan tutarı girer, para üstü
    /// anında gösterilir. Kurallar SatisValidator / SatisService'te; bu form yalnızca ekrandır.
    /// "Satışı Tamamla" ile DialogResult.OK döner.
    /// </summary>
    public partial class FrmNakitOdeme : Form
    {
        private readonly decimal _toplam;

        /// <summary>Müşteriden alınan nakit (OK ile kapandıysa geçerli).</summary>
        public decimal AlinanTutar { get; private set; }

        /// <summary>Müşteriye verilecek para üstü (OK ile kapandıysa geçerli).</summary>
        public decimal ParaUstu { get; private set; }

        public FrmNakitOdeme(decimal toplam)
        {
            InitializeComponent();
            _toplam = toplam;
        }

        private void FrmNakitOdeme_Load(object sender, EventArgs e)
        {
            lblToplam.Text = Bicim.Para(_toplam);
            HizliTutarButonlariniOlustur();
            Guncelle();
            txtAlinan.Select();
        }

        private void HizliTutarButonlariniOlustur()
        {
            var tutarlar = SatisService.HizliTutarlar(_toplam);
            int genislik = (flpHizliTutarlar.ClientSize.Width - tutarlar.Count * 6) / tutarlar.Count;

            for (int i = 0; i < tutarlar.Count; i++)
            {
                decimal tutar = tutarlar[i];
                var buton = new Button
                {
                    Text = i == 0 ? "Tam" : tutar.ToString("0.##", Bicim.Tr),
                    Tag = tutar,
                    Width = genislik,
                    Height = 40,
                    Margin = new Padding(0, 0, 6, 0),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    TabStop = false,
                    UseVisualStyleBackColor = true
                };
                buton.Click += HizliTutar_Click;
                flpHizliTutarlar.Controls.Add(buton);
            }
        }

        private void HizliTutar_Click(object sender, EventArgs e)
        {
            txtAlinan.Text = ((decimal)((Button)sender).Tag).ToString("0.##", Bicim.Tr);
            txtAlinan.Select();
            txtAlinan.SelectionStart = txtAlinan.TextLength;
        }

        private void txtAlinan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;          // Backspace vb.
            if (char.IsDigit(e.KeyChar)) return;

            // Nokta da virgül sayılır; tek ondalık ayırıcıya izin ver.
            if ((e.KeyChar == ',' || e.KeyChar == '.') && !txtAlinan.Text.Contains(","))
            {
                e.KeyChar = ',';
                return;
            }
            e.Handled = true;
        }

        private void txtAlinan_TextChanged(object sender, EventArgs e)
        {
            Guncelle();
        }

        /// <summary>Girilen tutara göre para üstünü (ya da eksik tutarı) gösterir.</summary>
        private void Guncelle()
        {
            var sonuc = SatisValidator.AlinanTutarDogrula(txtAlinan.Text, _toplam, out decimal alinan);
            btnTamam.Enabled = sonuc.Basarili;

            if (sonuc.Basarili)
            {
                lblParaUstu.Text = Bicim.Para(SatisService.ParaUstuHesapla(_toplam, alinan));
                lblParaUstu.ForeColor = Color.ForestGreen;
                lblParaUstu.BackColor = Color.Honeydew;
            }
            else if (alinan > 0 && alinan < _toplam)
            {
                lblParaUstu.Text = "Eksik: " + Bicim.Para(_toplam - alinan);
                lblParaUstu.ForeColor = Color.Firebrick;
                lblParaUstu.BackColor = Color.MistyRose;
            }
            else
            {
                lblParaUstu.Text = "-";
                lblParaUstu.ForeColor = Color.DimGray;
                lblParaUstu.BackColor = Color.WhiteSmoke;
            }
        }

        private void btnTamam_Click(object sender, EventArgs e)
        {
            var sonuc = SatisValidator.AlinanTutarDogrula(txtAlinan.Text, _toplam, out decimal alinan);
            if (!sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAlinan.Select();
                return;
            }

            AlinanTutar = alinan;
            ParaUstu = SatisService.ParaUstuHesapla(_toplam, alinan);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
