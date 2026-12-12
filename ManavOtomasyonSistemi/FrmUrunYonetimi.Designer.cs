namespace ManavOtomasyonSistemi
{
    partial class FrmUrunYonetimi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.lblMod = new System.Windows.Forms.Label();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblBirim = new System.Windows.Forms.Label();
            this.cmbBirim = new System.Windows.Forms.ComboBox();
            this.lblAlisFiyati = new System.Windows.Forms.Label();
            this.txtAlisFiyati = new System.Windows.Forms.TextBox();
            this.lblSatisFiyati = new System.Windows.Forms.Label();
            this.txtSatisFiyati = new System.Windows.Forms.TextBox();
            this.lblMevcutStok = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.btnStokEkle = new System.Windows.Forms.Button();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.picGorsel = new System.Windows.Forms.PictureBox();
            this.btnGorselSec = new System.Windows.Forms.Button();
            this.btnGorselKaldir = new System.Windows.Forms.Button();
            this.lblGorselBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGorsel)).BeginInit();
            this.grpBilgiler.SuspendLayout();
            this.SuspendLayout();
            //
            // lblArama
            //
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblArama.Location = new System.Drawing.Point(15, 16);
            this.lblArama.Name = "lblArama";
            this.lblArama.Text = "Ürün Ara:";
            //
            // txtArama
            //
            this.txtArama.Location = new System.Drawing.Point(95, 12);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(300, 22);
            this.txtArama.TabIndex = 0;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            //
            // lblKayitSayisi
            //
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.DimGray;
            this.lblKayitSayisi.Location = new System.Drawing.Point(455, 15);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(200, 20);
            this.lblKayitSayisi.Text = "0 ürün";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dgvUrunler
            //
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.AllowUserToResizeRows = false;
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrunler.Location = new System.Drawing.Point(15, 45);
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.RowHeadersVisible = false;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.Size = new System.Drawing.Size(640, 580);
            this.dgvUrunler.TabIndex = 1;
            this.dgvUrunler.SelectionChanged += new System.EventHandler(this.dgvUrunler_SelectionChanged);
            //
            // grpBilgiler
            //
            this.grpBilgiler.Controls.Add(this.lblMod);
            this.grpBilgiler.Controls.Add(this.lblUrunAdi);
            this.grpBilgiler.Controls.Add(this.txtUrunAdi);
            this.grpBilgiler.Controls.Add(this.lblKategori);
            this.grpBilgiler.Controls.Add(this.cmbKategori);
            this.grpBilgiler.Controls.Add(this.lblBirim);
            this.grpBilgiler.Controls.Add(this.cmbBirim);
            this.grpBilgiler.Controls.Add(this.lblAlisFiyati);
            this.grpBilgiler.Controls.Add(this.txtAlisFiyati);
            this.grpBilgiler.Controls.Add(this.lblSatisFiyati);
            this.grpBilgiler.Controls.Add(this.txtSatisFiyati);
            this.grpBilgiler.Controls.Add(this.lblMevcutStok);
            this.grpBilgiler.Controls.Add(this.lblStok);
            this.grpBilgiler.Controls.Add(this.txtStok);
            this.grpBilgiler.Controls.Add(this.btnStokEkle);
            this.grpBilgiler.Controls.Add(this.btnYeni);
            this.grpBilgiler.Controls.Add(this.btnEkle);
            this.grpBilgiler.Controls.Add(this.btnGuncelle);
            this.grpBilgiler.Controls.Add(this.btnSil);
            this.grpBilgiler.Controls.Add(this.picGorsel);
            this.grpBilgiler.Controls.Add(this.btnGorselSec);
            this.grpBilgiler.Controls.Add(this.btnGorselKaldir);
            this.grpBilgiler.Controls.Add(this.lblGorselBilgi);
            this.grpBilgiler.Location = new System.Drawing.Point(670, 39);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(315, 586);
            this.grpBilgiler.TabIndex = 2;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Ürün Bilgileri";
            //
            // lblMod
            //
            this.lblMod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMod.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblMod.Location = new System.Drawing.Point(15, 25);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(285, 20);
            this.lblMod.Text = "Yeni ürün";
            //
            // lblUrunAdi
            //
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Location = new System.Drawing.Point(15, 55);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Text = "Ürün Adı:";
            //
            // txtUrunAdi
            //
            this.txtUrunAdi.Location = new System.Drawing.Point(15, 75);
            this.txtUrunAdi.MaxLength = 100;
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(285, 22);
            this.txtUrunAdi.TabIndex = 0;
            //
            // lblKategori
            //
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(15, 107);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Text = "Kategori:";
            //
            // cmbKategori
            //
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Location = new System.Drawing.Point(15, 127);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(285, 24);
            this.cmbKategori.TabIndex = 1;
            //
            // lblBirim
            //
            this.lblBirim.AutoSize = true;
            this.lblBirim.Location = new System.Drawing.Point(15, 159);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Text = "Birim:";
            //
            // cmbBirim
            //
            this.cmbBirim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBirim.Location = new System.Drawing.Point(15, 179);
            this.cmbBirim.Name = "cmbBirim";
            this.cmbBirim.Size = new System.Drawing.Size(285, 24);
            this.cmbBirim.TabIndex = 2;
            this.cmbBirim.SelectedIndexChanged += new System.EventHandler(this.cmbBirim_SelectedIndexChanged);
            //
            // lblAlisFiyati
            //
            this.lblAlisFiyati.AutoSize = true;
            this.lblAlisFiyati.Location = new System.Drawing.Point(15, 211);
            this.lblAlisFiyati.Name = "lblAlisFiyati";
            this.lblAlisFiyati.Text = "Alış Fiyatı (₺):";
            //
            // txtAlisFiyati
            //
            this.txtAlisFiyati.Location = new System.Drawing.Point(15, 231);
            this.txtAlisFiyati.Name = "txtAlisFiyati";
            this.txtAlisFiyati.Size = new System.Drawing.Size(137, 22);
            this.txtAlisFiyati.TabIndex = 3;
            this.txtAlisFiyati.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAlisFiyati.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SayiKutusu_KeyPress);
            //
            // lblSatisFiyati
            //
            this.lblSatisFiyati.AutoSize = true;
            this.lblSatisFiyati.Location = new System.Drawing.Point(163, 211);
            this.lblSatisFiyati.Name = "lblSatisFiyati";
            this.lblSatisFiyati.Text = "Satış Fiyatı (₺):";
            //
            // txtSatisFiyati
            //
            this.txtSatisFiyati.Location = new System.Drawing.Point(163, 231);
            this.txtSatisFiyati.Name = "txtSatisFiyati";
            this.txtSatisFiyati.Size = new System.Drawing.Size(137, 22);
            this.txtSatisFiyati.TabIndex = 4;
            this.txtSatisFiyati.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSatisFiyati.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SayiKutusu_KeyPress);
            //
            // lblMevcutStok
            //
            this.lblMevcutStok.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMevcutStok.Location = new System.Drawing.Point(15, 265);
            this.lblMevcutStok.Name = "lblMevcutStok";
            this.lblMevcutStok.Size = new System.Drawing.Size(285, 22);
            this.lblMevcutStok.Text = "Mevcut stok: -";
            this.lblMevcutStok.Visible = false;
            //
            // lblStok
            //
            this.lblStok.AutoSize = true;
            this.lblStok.Location = new System.Drawing.Point(15, 290);
            this.lblStok.Name = "lblStok";
            this.lblStok.Text = "Stok Miktarı:";
            //
            // txtStok
            //
            this.txtStok.Location = new System.Drawing.Point(15, 310);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(137, 22);
            this.txtStok.TabIndex = 5;
            this.txtStok.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtStok.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SayiKutusu_KeyPress);
            //
            // btnStokEkle
            //
            this.btnStokEkle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnStokEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokEkle.ForeColor = System.Drawing.Color.White;
            this.btnStokEkle.Location = new System.Drawing.Point(163, 307);
            this.btnStokEkle.Name = "btnStokEkle";
            this.btnStokEkle.Size = new System.Drawing.Size(137, 28);
            this.btnStokEkle.TabIndex = 6;
            this.btnStokEkle.Text = "+ Stoğa Ekle";
            this.btnStokEkle.UseVisualStyleBackColor = false;
            this.btnStokEkle.Visible = false;
            this.btnStokEkle.Click += new System.EventHandler(this.btnStokEkle_Click);
            //
            // btnYeni
            //
            this.btnYeni.Location = new System.Drawing.Point(15, 475);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(137, 38);
            this.btnYeni.TabIndex = 7;
            this.btnYeni.Text = "Yeni / Temizle";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            //
            // btnEkle
            //
            this.btnEkle.BackColor = System.Drawing.Color.ForestGreen;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(163, 475);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(137, 38);
            this.btnEkle.TabIndex = 8;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(15, 523);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(137, 38);
            this.btnGuncelle.TabIndex = 9;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.BackColor = System.Drawing.Color.Firebrick;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(163, 523);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(137, 38);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // picGorsel
            //
            this.picGorsel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picGorsel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picGorsel.Location = new System.Drawing.Point(15, 345);
            this.picGorsel.Name = "picGorsel";
            this.picGorsel.Size = new System.Drawing.Size(110, 110);
            this.picGorsel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGorsel.TabIndex = 11;
            this.picGorsel.TabStop = false;
            //
            // btnGorselSec
            //
            this.btnGorselSec.Location = new System.Drawing.Point(135, 345);
            this.btnGorselSec.Name = "btnGorselSec";
            this.btnGorselSec.Size = new System.Drawing.Size(165, 32);
            this.btnGorselSec.TabIndex = 12;
            this.btnGorselSec.Text = "Görsel Seç...";
            this.btnGorselSec.UseVisualStyleBackColor = true;
            this.btnGorselSec.Click += new System.EventHandler(this.btnGorselSec_Click);
            //
            // btnGorselKaldir
            //
            this.btnGorselKaldir.Location = new System.Drawing.Point(135, 385);
            this.btnGorselKaldir.Name = "btnGorselKaldir";
            this.btnGorselKaldir.Size = new System.Drawing.Size(165, 32);
            this.btnGorselKaldir.TabIndex = 13;
            this.btnGorselKaldir.Text = "Görseli Kaldır";
            this.btnGorselKaldir.UseVisualStyleBackColor = true;
            this.btnGorselKaldir.Click += new System.EventHandler(this.btnGorselKaldir_Click);
            //
            // lblGorselBilgi
            //
            this.lblGorselBilgi.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblGorselBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblGorselBilgi.Location = new System.Drawing.Point(135, 421);
            this.lblGorselBilgi.Name = "lblGorselBilgi";
            this.lblGorselBilgi.Size = new System.Drawing.Size(165, 34);
            this.lblGorselBilgi.TabIndex = 14;
            this.lblGorselBilgi.Text = "Görsel yok";
            //
            // btnKapat
            //
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(860, 635);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(125, 32);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            //
            // FrmUrunYonetimi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.grpBilgiler);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.lblArama);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmUrunYonetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ürün ve Stok Yönetimi";
            this.Load += new System.EventHandler(this.FrmUrunYonetimi_Load);
            this.Shown += new System.EventHandler(this.FrmUrunYonetimi_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGorsel)).EndInit();
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.PictureBox picGorsel;
        private System.Windows.Forms.Button btnGorselSec;
        private System.Windows.Forms.Button btnGorselKaldir;
        private System.Windows.Forms.Label lblGorselBilgi;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblBirim;
        private System.Windows.Forms.ComboBox cmbBirim;
        private System.Windows.Forms.Label lblAlisFiyati;
        private System.Windows.Forms.TextBox txtAlisFiyati;
        private System.Windows.Forms.Label lblSatisFiyati;
        private System.Windows.Forms.TextBox txtSatisFiyati;
        private System.Windows.Forms.Label lblMevcutStok;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Button btnStokEkle;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKapat;
    }
}
