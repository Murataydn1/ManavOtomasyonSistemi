namespace ManavOtomasyonSistemi
{
    partial class FrmSatis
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
            this.tlpAna = new System.Windows.Forms.TableLayoutPanel();
            this.tlpSol = new System.Windows.Forms.TableLayoutPanel();
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.flpKategoriler = new System.Windows.Forms.FlowLayoutPanel();
            this.flpUrunler = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlOrta = new System.Windows.Forms.Panel();
            this.lblSeciliBaslik = new System.Windows.Forms.Label();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.lblBirimFiyat = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.lblMiktarBaslik = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.btnKisayol250 = new System.Windows.Forms.Button();
            this.btnKisayol500 = new System.Windows.Forms.Button();
            this.btnKisayol1000 = new System.Windows.Forms.Button();
            this.tlpTusTakimi = new System.Windows.Forms.TableLayoutPanel();
            this.lblTutar = new System.Windows.Forms.Label();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.tlpSag = new System.Windows.Forms.TableLayoutPanel();
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.flpSepetButonlari = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSatirSil = new System.Windows.Forms.Button();
            this.btnSepetiTemizle = new System.Windows.Forms.Button();
            this.lblGenelToplam = new System.Windows.Forms.Label();
            this.tlpOdeme = new System.Windows.Forms.TableLayoutPanel();
            this.btnNakit = new System.Windows.Forms.Button();
            this.btnKart = new System.Windows.Forms.Button();
            this.tlpAna.SuspendLayout();
            this.tlpSol.SuspendLayout();
            this.pnlOrta.SuspendLayout();
            this.tlpSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            this.flpSepetButonlari.SuspendLayout();
            this.tlpOdeme.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpAna
            // 
            this.tlpAna.ColumnCount = 3;
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 370F));
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAna.Controls.Add(this.tlpSol, 0, 0);
            this.tlpAna.Controls.Add(this.pnlOrta, 1, 0);
            this.tlpAna.Controls.Add(this.tlpSag, 2, 0);
            this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAna.Location = new System.Drawing.Point(0, 0);
            this.tlpAna.Name = "tlpAna";
            this.tlpAna.Padding = new System.Windows.Forms.Padding(5);
            this.tlpAna.RowCount = 1;
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Size = new System.Drawing.Size(1280, 720);
            this.tlpAna.TabIndex = 0;
            // 
            // tlpSol
            // 
            this.tlpSol.ColumnCount = 1;
            this.tlpSol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSol.Controls.Add(this.lblArama, 0, 0);
            this.tlpSol.Controls.Add(this.txtArama, 0, 1);
            this.tlpSol.Controls.Add(this.flpKategoriler, 0, 2);
            this.tlpSol.Controls.Add(this.flpUrunler, 0, 3);
            this.tlpSol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSol.Location = new System.Drawing.Point(8, 8);
            this.tlpSol.Name = "tlpSol";
            this.tlpSol.RowCount = 4;
            this.tlpSol.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSol.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpSol.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSol.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSol.Size = new System.Drawing.Size(444, 704);
            this.tlpSol.TabIndex = 0;
            // 
            // lblArama
            // 
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblArama.Location = new System.Drawing.Point(3, 3);
            this.lblArama.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(77, 20);
            this.lblArama.TabIndex = 0;
            this.lblArama.Text = "Ürün Ara:";
            // 
            // txtArama
            // 
            this.txtArama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtArama.Location = new System.Drawing.Point(3, 26);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(438, 36);
            this.txtArama.TabIndex = 0;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // flpKategoriler
            // 
            this.flpKategoriler.AutoSize = true;
            this.flpKategoriler.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpKategoriler.Location = new System.Drawing.Point(3, 64);
            this.flpKategoriler.Name = "flpKategoriler";
            this.flpKategoriler.Size = new System.Drawing.Size(438, 1);
            this.flpKategoriler.TabIndex = 1;
            // 
            // flpUrunler
            // 
            this.flpUrunler.AutoScroll = true;
            this.flpUrunler.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flpUrunler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpUrunler.Location = new System.Drawing.Point(3, 70);
            this.flpUrunler.Name = "flpUrunler";
            this.flpUrunler.Size = new System.Drawing.Size(438, 631);
            this.flpUrunler.TabIndex = 2;
            // 
            // pnlOrta
            // 
            this.pnlOrta.BackColor = System.Drawing.Color.Honeydew;
            this.pnlOrta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrta.Controls.Add(this.lblSeciliBaslik);
            this.pnlOrta.Controls.Add(this.lblUrunAdi);
            this.pnlOrta.Controls.Add(this.lblBirimFiyat);
            this.pnlOrta.Controls.Add(this.lblStok);
            this.pnlOrta.Controls.Add(this.lblMiktarBaslik);
            this.pnlOrta.Controls.Add(this.txtMiktar);
            this.pnlOrta.Controls.Add(this.btnKisayol250);
            this.pnlOrta.Controls.Add(this.btnKisayol500);
            this.pnlOrta.Controls.Add(this.btnKisayol1000);
            this.pnlOrta.Controls.Add(this.tlpTusTakimi);
            this.pnlOrta.Controls.Add(this.lblTutar);
            this.pnlOrta.Controls.Add(this.btnSepeteEkle);
            this.pnlOrta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrta.Location = new System.Drawing.Point(458, 8);
            this.pnlOrta.Name = "pnlOrta";
            this.pnlOrta.Size = new System.Drawing.Size(364, 704);
            this.pnlOrta.TabIndex = 1;
            // 
            // lblSeciliBaslik
            // 
            this.lblSeciliBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSeciliBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblSeciliBaslik.Location = new System.Drawing.Point(15, 8);
            this.lblSeciliBaslik.Name = "lblSeciliBaslik";
            this.lblSeciliBaslik.Size = new System.Drawing.Size(330, 20);
            this.lblSeciliBaslik.TabIndex = 0;
            this.lblSeciliBaslik.Text = "SEÇİLİ ÜRÜN";
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblUrunAdi.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblUrunAdi.Location = new System.Drawing.Point(12, 28);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(335, 40);
            this.lblUrunAdi.TabIndex = 1;
            this.lblUrunAdi.Text = "Soldan ürün seçin";
            // 
            // lblBirimFiyat
            // 
            this.lblBirimFiyat.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblBirimFiyat.Location = new System.Drawing.Point(15, 70);
            this.lblBirimFiyat.Name = "lblBirimFiyat";
            this.lblBirimFiyat.Size = new System.Drawing.Size(330, 26);
            this.lblBirimFiyat.TabIndex = 2;
            this.lblBirimFiyat.Text = "Birim fiyat: -";
            // 
            // lblStok
            // 
            this.lblStok.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStok.ForeColor = System.Drawing.Color.DimGray;
            this.lblStok.Location = new System.Drawing.Point(15, 96);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(330, 22);
            this.lblStok.TabIndex = 3;
            this.lblStok.Text = "Stok: -";
            // 
            // lblMiktarBaslik
            // 
            this.lblMiktarBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMiktarBaslik.Location = new System.Drawing.Point(15, 124);
            this.lblMiktarBaslik.Name = "lblMiktarBaslik";
            this.lblMiktarBaslik.Size = new System.Drawing.Size(330, 22);
            this.lblMiktarBaslik.TabIndex = 4;
            this.lblMiktarBaslik.Text = "Miktar:";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.txtMiktar.Location = new System.Drawing.Point(15, 148);
            this.txtMiktar.MaxLength = 10;
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(330, 56);
            this.txtMiktar.TabIndex = 0;
            this.txtMiktar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMiktar.TextChanged += new System.EventHandler(this.txtMiktar_TextChanged);
            this.txtMiktar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMiktar_KeyDown);
            this.txtMiktar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMiktar_KeyPress);
            // 
            // btnKisayol250
            // 
            this.btnKisayol250.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKisayol250.Location = new System.Drawing.Point(15, 203);
            this.btnKisayol250.Name = "btnKisayol250";
            this.btnKisayol250.Size = new System.Drawing.Size(104, 42);
            this.btnKisayol250.TabIndex = 1;
            this.btnKisayol250.Tag = "0,250";
            this.btnKisayol250.Text = "0,250";
            this.btnKisayol250.UseVisualStyleBackColor = true;
            this.btnKisayol250.Click += new System.EventHandler(this.btnKisayol_Click);
            // 
            // btnKisayol500
            // 
            this.btnKisayol500.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKisayol500.Location = new System.Drawing.Point(128, 203);
            this.btnKisayol500.Name = "btnKisayol500";
            this.btnKisayol500.Size = new System.Drawing.Size(104, 42);
            this.btnKisayol500.TabIndex = 2;
            this.btnKisayol500.Tag = "0,500";
            this.btnKisayol500.Text = "0,500";
            this.btnKisayol500.UseVisualStyleBackColor = true;
            this.btnKisayol500.Click += new System.EventHandler(this.btnKisayol_Click);
            // 
            // btnKisayol1000
            // 
            this.btnKisayol1000.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKisayol1000.Location = new System.Drawing.Point(241, 203);
            this.btnKisayol1000.Name = "btnKisayol1000";
            this.btnKisayol1000.Size = new System.Drawing.Size(104, 42);
            this.btnKisayol1000.TabIndex = 3;
            this.btnKisayol1000.Tag = "1,000";
            this.btnKisayol1000.Text = "1,000";
            this.btnKisayol1000.UseVisualStyleBackColor = true;
            this.btnKisayol1000.Click += new System.EventHandler(this.btnKisayol_Click);
            // 
            // tlpTusTakimi
            // 
            this.tlpTusTakimi.ColumnCount = 3;
            this.tlpTusTakimi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpTusTakimi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpTusTakimi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpTusTakimi.Location = new System.Drawing.Point(12, 252);
            this.tlpTusTakimi.Name = "tlpTusTakimi";
            this.tlpTusTakimi.RowCount = 4;
            this.tlpTusTakimi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTusTakimi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTusTakimi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTusTakimi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTusTakimi.Size = new System.Drawing.Size(336, 248);
            this.tlpTusTakimi.TabIndex = 4;
            // 
            // lblTutar
            // 
            this.lblTutar.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTutar.Location = new System.Drawing.Point(15, 506);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(330, 36);
            this.lblTutar.TabIndex = 5;
            this.lblTutar.Text = "Tutar: 0,00 ₺";
            this.lblTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSepeteEkle
            // 
            this.btnSepeteEkle.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSepeteEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepeteEkle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnSepeteEkle.ForeColor = System.Drawing.Color.White;
            this.btnSepeteEkle.Location = new System.Drawing.Point(15, 548);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(330, 62);
            this.btnSepeteEkle.TabIndex = 5;
            this.btnSepeteEkle.Text = "SEPETE EKLE  (Enter)";
            this.btnSepeteEkle.UseVisualStyleBackColor = false;
            this.btnSepeteEkle.Click += new System.EventHandler(this.btnSepeteEkle_Click);
            // 
            // tlpSag
            // 
            this.tlpSag.ColumnCount = 1;
            this.tlpSag.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSag.Controls.Add(this.dgvSepet, 0, 0);
            this.tlpSag.Controls.Add(this.flpSepetButonlari, 0, 1);
            this.tlpSag.Controls.Add(this.lblGenelToplam, 0, 2);
            this.tlpSag.Controls.Add(this.tlpOdeme, 0, 3);
            this.tlpSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSag.Location = new System.Drawing.Point(828, 8);
            this.tlpSag.Name = "tlpSag";
            this.tlpSag.RowCount = 4;
            this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpSag.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpSag.Size = new System.Drawing.Size(444, 704);
            this.tlpSag.TabIndex = 2;
            // 
            // dgvSepet
            // 
            this.dgvSepet.AllowUserToAddRows = false;
            this.dgvSepet.AllowUserToDeleteRows = false;
            this.dgvSepet.AllowUserToResizeRows = false;
            this.dgvSepet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSepet.BackgroundColor = System.Drawing.Color.White;
            this.dgvSepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSepet.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvSepet.Location = new System.Drawing.Point(3, 3);
            this.dgvSepet.MultiSelect = false;
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.ReadOnly = true;
            this.dgvSepet.RowHeadersVisible = false;
            this.dgvSepet.RowHeadersWidth = 51;
            this.dgvSepet.RowTemplate.Height = 32;
            this.dgvSepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSepet.Size = new System.Drawing.Size(438, 484);
            this.dgvSepet.TabIndex = 0;
            // 
            // flpSepetButonlari
            // 
            this.flpSepetButonlari.Controls.Add(this.btnSatirSil);
            this.flpSepetButonlari.Controls.Add(this.btnSepetiTemizle);
            this.flpSepetButonlari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSepetButonlari.Location = new System.Drawing.Point(3, 493);
            this.flpSepetButonlari.Name = "flpSepetButonlari";
            this.flpSepetButonlari.Size = new System.Drawing.Size(438, 46);
            this.flpSepetButonlari.TabIndex = 1;
            // 
            // btnSatirSil
            // 
            this.btnSatirSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSatirSil.Location = new System.Drawing.Point(3, 3);
            this.btnSatirSil.Name = "btnSatirSil";
            this.btnSatirSil.Size = new System.Drawing.Size(200, 42);
            this.btnSatirSil.TabIndex = 0;
            this.btnSatirSil.Text = "Seçili Satırı Çıkar";
            this.btnSatirSil.UseVisualStyleBackColor = true;
            this.btnSatirSil.Click += new System.EventHandler(this.btnSatirSil_Click);
            // 
            // btnSepetiTemizle
            // 
            this.btnSepetiTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSepetiTemizle.ForeColor = System.Drawing.Color.Firebrick;
            this.btnSepetiTemizle.Location = new System.Drawing.Point(209, 3);
            this.btnSepetiTemizle.Name = "btnSepetiTemizle";
            this.btnSepetiTemizle.Size = new System.Drawing.Size(200, 42);
            this.btnSepetiTemizle.TabIndex = 1;
            this.btnSepetiTemizle.Text = "Sepeti Temizle";
            this.btnSepetiTemizle.UseVisualStyleBackColor = true;
            this.btnSepetiTemizle.Click += new System.EventHandler(this.btnSepetiTemizle_Click);
            // 
            // lblGenelToplam
            // 
            this.lblGenelToplam.BackColor = System.Drawing.Color.Black;
            this.lblGenelToplam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGenelToplam.Font = new System.Drawing.Font("Consolas", 28F, System.Drawing.FontStyle.Bold);
            this.lblGenelToplam.ForeColor = System.Drawing.Color.Lime;
            this.lblGenelToplam.Location = new System.Drawing.Point(3, 542);
            this.lblGenelToplam.Name = "lblGenelToplam";
            this.lblGenelToplam.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblGenelToplam.Size = new System.Drawing.Size(438, 72);
            this.lblGenelToplam.TabIndex = 2;
            this.lblGenelToplam.Text = "TOPLAM: 0,00 ₺";
            this.lblGenelToplam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlpOdeme
            // 
            this.tlpOdeme.ColumnCount = 2;
            this.tlpOdeme.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpOdeme.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpOdeme.Controls.Add(this.btnNakit, 0, 0);
            this.tlpOdeme.Controls.Add(this.btnKart, 1, 0);
            this.tlpOdeme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOdeme.Location = new System.Drawing.Point(3, 617);
            this.tlpOdeme.Name = "tlpOdeme";
            this.tlpOdeme.RowCount = 1;
            this.tlpOdeme.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdeme.Size = new System.Drawing.Size(438, 84);
            this.tlpOdeme.TabIndex = 3;
            // 
            // btnNakit
            // 
            this.btnNakit.BackColor = System.Drawing.Color.SeaGreen;
            this.btnNakit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNakit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNakit.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnNakit.ForeColor = System.Drawing.Color.White;
            this.btnNakit.Location = new System.Drawing.Point(3, 3);
            this.btnNakit.Name = "btnNakit";
            this.btnNakit.Size = new System.Drawing.Size(213, 78);
            this.btnNakit.TabIndex = 0;
            this.btnNakit.Tag = "Nakit";
            this.btnNakit.Text = "NAKİT";
            this.btnNakit.UseVisualStyleBackColor = false;
            this.btnNakit.Click += new System.EventHandler(this.btnOdeme_Click);
            // 
            // btnKart
            // 
            this.btnKart.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnKart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKart.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnKart.ForeColor = System.Drawing.Color.White;
            this.btnKart.Location = new System.Drawing.Point(222, 3);
            this.btnKart.Name = "btnKart";
            this.btnKart.Size = new System.Drawing.Size(213, 78);
            this.btnKart.TabIndex = 1;
            this.btnKart.Tag = "Kart";
            this.btnKart.Text = "KART";
            this.btnKart.UseVisualStyleBackColor = false;
            this.btnKart.Click += new System.EventHandler(this.btnOdeme_Click);
            // 
            // FrmSatis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.tlpAna);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1150, 700);
            this.Name = "FrmSatis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Satış";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmSatis_Load);
            this.tlpAna.ResumeLayout(false);
            this.tlpSol.ResumeLayout(false);
            this.tlpSol.PerformLayout();
            this.pnlOrta.ResumeLayout(false);
            this.pnlOrta.PerformLayout();
            this.tlpSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            this.flpSepetButonlari.ResumeLayout(false);
            this.tlpOdeme.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpAna;
        private System.Windows.Forms.TableLayoutPanel tlpSol;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.FlowLayoutPanel flpKategoriler;
        private System.Windows.Forms.FlowLayoutPanel flpUrunler;
        private System.Windows.Forms.Panel pnlOrta;
        private System.Windows.Forms.Label lblSeciliBaslik;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.Label lblBirimFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.Label lblMiktarBaslik;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Button btnKisayol250;
        private System.Windows.Forms.Button btnKisayol500;
        private System.Windows.Forms.Button btnKisayol1000;
        private System.Windows.Forms.TableLayoutPanel tlpTusTakimi;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.Button btnSepeteEkle;
        private System.Windows.Forms.TableLayoutPanel tlpSag;
        private System.Windows.Forms.DataGridView dgvSepet;
        private System.Windows.Forms.FlowLayoutPanel flpSepetButonlari;
        private System.Windows.Forms.Button btnSatirSil;
        private System.Windows.Forms.Button btnSepetiTemizle;
        private System.Windows.Forms.Label lblGenelToplam;
        private System.Windows.Forms.TableLayoutPanel tlpOdeme;
        private System.Windows.Forms.Button btnNakit;
        private System.Windows.Forms.Button btnKart;
    }
}
