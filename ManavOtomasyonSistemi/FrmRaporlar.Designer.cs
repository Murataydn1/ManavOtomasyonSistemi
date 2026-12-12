namespace ManavOtomasyonSistemi
{
    partial class FrmRaporlar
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
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnListele = new System.Windows.Forms.Button();
            this.lblKisitBilgi = new System.Windows.Forms.Label();
            this.pnlNakit = new System.Windows.Forms.Panel();
            this.lblNakitBaslik = new System.Windows.Forms.Label();
            this.lblNakit = new System.Windows.Forms.Label();
            this.lblNakitParaUstu = new System.Windows.Forms.Label();
            this.pnlKart = new System.Windows.Forms.Panel();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.lblKart = new System.Windows.Forms.Label();
            this.pnlCiro = new System.Windows.Forms.Panel();
            this.lblCiroBaslik = new System.Windows.Forms.Label();
            this.lblCiro = new System.Windows.Forms.Label();
            this.pnlFisSayisi = new System.Windows.Forms.Panel();
            this.lblFisSayisiBaslik = new System.Windows.Forms.Label();
            this.lblFisSayisi = new System.Windows.Forms.Label();
            this.pnlKar = new System.Windows.Forms.Panel();
            this.lblKarBaslik = new System.Windows.Forms.Label();
            this.lblKar = new System.Windows.Forms.Label();
            this.lblFisler = new System.Windows.Forms.Label();
            this.dgvFisler = new System.Windows.Forms.DataGridView();
            this.lblFisDetay = new System.Windows.Forms.Label();
            this.dgvFisDetay = new System.Windows.Forms.DataGridView();
            this.btnKapat = new System.Windows.Forms.Button();
            this.pnlNakit.SuspendLayout();
            this.pnlKart.SuspendLayout();
            this.pnlCiro.SuspendLayout();
            this.pnlFisSayisi.SuspendLayout();
            this.pnlKar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFisler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFisDetay)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslangic
            //
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(15, 18);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Text = "Başlangıç:";
            //
            // dtpBaslangic
            //
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(95, 14);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(130, 22);
            this.dtpBaslangic.TabIndex = 0;
            //
            // lblBitis
            //
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(245, 18);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Text = "Bitiş:";
            //
            // dtpBitis
            //
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(290, 14);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(130, 22);
            this.dtpBitis.TabIndex = 1;
            //
            // btnListele
            //
            this.btnListele.BackColor = System.Drawing.Color.ForestGreen;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(440, 10);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(120, 30);
            this.btnListele.TabIndex = 2;
            this.btnListele.Text = "Listele / Yenile";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            //
            // lblKisitBilgi
            //
            this.lblKisitBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblKisitBilgi.Location = new System.Drawing.Point(575, 15);
            this.lblKisitBilgi.Name = "lblKisitBilgi";
            this.lblKisitBilgi.Size = new System.Drawing.Size(410, 20);
            this.lblKisitBilgi.Text = "";
            //
            // pnlNakit
            //
            this.pnlNakit.BackColor = System.Drawing.Color.Honeydew;
            this.pnlNakit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNakit.Controls.Add(this.lblNakit);
            this.pnlNakit.Controls.Add(this.lblNakitBaslik);
            this.pnlNakit.Controls.Add(this.lblNakitParaUstu);
            this.pnlNakit.Location = new System.Drawing.Point(15, 55);
            this.pnlNakit.Name = "pnlNakit";
            this.pnlNakit.Size = new System.Drawing.Size(180, 80);
            //
            // lblNakitBaslik
            //
            this.lblNakitBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNakitBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNakitBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblNakitBaslik.Name = "lblNakitBaslik";
            this.lblNakitBaslik.Size = new System.Drawing.Size(178, 24);
            this.lblNakitBaslik.Text = "NAKİT";
            this.lblNakitBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblNakit
            //
            this.lblNakit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNakit.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblNakit.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblNakit.Name = "lblNakit";
            this.lblNakit.Text = "0,00 ₺";
            this.lblNakit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblNakitParaUstu
            //
            this.lblNakitParaUstu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblNakitParaUstu.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblNakitParaUstu.ForeColor = System.Drawing.Color.DimGray;
            this.lblNakitParaUstu.Name = "lblNakitParaUstu";
            this.lblNakitParaUstu.Size = new System.Drawing.Size(178, 18);
            this.lblNakitParaUstu.Text = "Verilen para üstü: 0,00 ₺";
            this.lblNakitParaUstu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlKart
            //
            this.pnlKart.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKart.Controls.Add(this.lblKart);
            this.pnlKart.Controls.Add(this.lblKartBaslik);
            this.pnlKart.Location = new System.Drawing.Point(205, 55);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(180, 80);
            //
            // lblKartBaslik
            //
            this.lblKartBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKartBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKartBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(178, 24);
            this.lblKartBaslik.Text = "KART";
            this.lblKartBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblKart
            //
            this.lblKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKart.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblKart.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblKart.Name = "lblKart";
            this.lblKart.Text = "0,00 ₺";
            this.lblKart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlCiro
            //
            this.pnlCiro.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlCiro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCiro.Controls.Add(this.lblCiro);
            this.pnlCiro.Controls.Add(this.lblCiroBaslik);
            this.pnlCiro.Location = new System.Drawing.Point(395, 55);
            this.pnlCiro.Name = "pnlCiro";
            this.pnlCiro.Size = new System.Drawing.Size(180, 80);
            //
            // lblCiroBaslik
            //
            this.lblCiroBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCiroBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCiroBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblCiroBaslik.Name = "lblCiroBaslik";
            this.lblCiroBaslik.Size = new System.Drawing.Size(178, 24);
            this.lblCiroBaslik.Text = "TOPLAM CİRO";
            this.lblCiroBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblCiro
            //
            this.lblCiro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCiro.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCiro.Name = "lblCiro";
            this.lblCiro.Text = "0,00 ₺";
            this.lblCiro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlFisSayisi
            //
            this.pnlFisSayisi.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFisSayisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFisSayisi.Controls.Add(this.lblFisSayisi);
            this.pnlFisSayisi.Controls.Add(this.lblFisSayisiBaslik);
            this.pnlFisSayisi.Location = new System.Drawing.Point(585, 55);
            this.pnlFisSayisi.Name = "pnlFisSayisi";
            this.pnlFisSayisi.Size = new System.Drawing.Size(180, 80);
            //
            // lblFisSayisiBaslik
            //
            this.lblFisSayisiBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFisSayisiBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFisSayisiBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblFisSayisiBaslik.Name = "lblFisSayisiBaslik";
            this.lblFisSayisiBaslik.Size = new System.Drawing.Size(178, 24);
            this.lblFisSayisiBaslik.Text = "FİŞ SAYISI";
            this.lblFisSayisiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblFisSayisi
            //
            this.lblFisSayisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFisSayisi.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblFisSayisi.Name = "lblFisSayisi";
            this.lblFisSayisi.Text = "0";
            this.lblFisSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlKar  (yalnızca yönetici)
            //
            this.pnlKar.BackColor = System.Drawing.Color.LightYellow;
            this.pnlKar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKar.Controls.Add(this.lblKar);
            this.pnlKar.Controls.Add(this.lblKarBaslik);
            this.pnlKar.Location = new System.Drawing.Point(775, 55);
            this.pnlKar.Name = "pnlKar";
            this.pnlKar.Size = new System.Drawing.Size(210, 80);
            //
            // lblKarBaslik
            //
            this.lblKarBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKarBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKarBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblKarBaslik.Name = "lblKarBaslik";
            this.lblKarBaslik.Size = new System.Drawing.Size(208, 24);
            this.lblKarBaslik.Text = "TAHMİNİ NET KÂR";
            this.lblKarBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblKar
            //
            this.lblKar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKar.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblKar.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblKar.Name = "lblKar";
            this.lblKar.Text = "0,00 ₺";
            this.lblKar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblFisler
            //
            this.lblFisler.AutoSize = true;
            this.lblFisler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFisler.Location = new System.Drawing.Point(15, 150);
            this.lblFisler.Name = "lblFisler";
            this.lblFisler.Text = "Fişler";
            //
            // dgvFisler
            //
            this.dgvFisler.AllowUserToAddRows = false;
            this.dgvFisler.AllowUserToDeleteRows = false;
            this.dgvFisler.AllowUserToResizeRows = false;
            this.dgvFisler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFisler.BackgroundColor = System.Drawing.Color.White;
            this.dgvFisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFisler.Location = new System.Drawing.Point(15, 172);
            this.dgvFisler.MultiSelect = false;
            this.dgvFisler.Name = "dgvFisler";
            this.dgvFisler.ReadOnly = true;
            this.dgvFisler.RowHeadersVisible = false;
            this.dgvFisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFisler.Size = new System.Drawing.Size(580, 395);
            this.dgvFisler.TabIndex = 3;
            this.dgvFisler.SelectionChanged += new System.EventHandler(this.dgvFisler_SelectionChanged);
            //
            // lblFisDetay
            //
            this.lblFisDetay.AutoSize = true;
            this.lblFisDetay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFisDetay.Location = new System.Drawing.Point(610, 150);
            this.lblFisDetay.Name = "lblFisDetay";
            this.lblFisDetay.Text = "Fiş Detayı";
            //
            // dgvFisDetay
            //
            this.dgvFisDetay.AllowUserToAddRows = false;
            this.dgvFisDetay.AllowUserToDeleteRows = false;
            this.dgvFisDetay.AllowUserToResizeRows = false;
            this.dgvFisDetay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFisDetay.BackgroundColor = System.Drawing.Color.White;
            this.dgvFisDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFisDetay.Location = new System.Drawing.Point(610, 172);
            this.dgvFisDetay.Name = "dgvFisDetay";
            this.dgvFisDetay.ReadOnly = true;
            this.dgvFisDetay.RowHeadersVisible = false;
            this.dgvFisDetay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFisDetay.Size = new System.Drawing.Size(375, 395);
            this.dgvFisDetay.TabIndex = 4;
            //
            // btnKapat
            //
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(860, 578);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(125, 32);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            //
            // FrmRaporlar
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.dgvFisDetay);
            this.Controls.Add(this.lblFisDetay);
            this.Controls.Add(this.dgvFisler);
            this.Controls.Add(this.lblFisler);
            this.Controls.Add(this.pnlKar);
            this.Controls.Add(this.pnlFisSayisi);
            this.Controls.Add(this.pnlCiro);
            this.Controls.Add(this.pnlKart);
            this.Controls.Add(this.pnlNakit);
            this.Controls.Add(this.lblKisitBilgi);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.lblBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.lblBaslangic);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kasa ve Raporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            this.pnlNakit.ResumeLayout(false);
            this.pnlKart.ResumeLayout(false);
            this.pnlCiro.ResumeLayout(false);
            this.pnlFisSayisi.ResumeLayout(false);
            this.pnlKar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFisler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFisDetay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblKisitBilgi;
        private System.Windows.Forms.Panel pnlNakit;
        private System.Windows.Forms.Label lblNakitBaslik;
        private System.Windows.Forms.Label lblNakit;
        private System.Windows.Forms.Label lblNakitParaUstu;
        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Label lblKart;
        private System.Windows.Forms.Panel pnlCiro;
        private System.Windows.Forms.Label lblCiroBaslik;
        private System.Windows.Forms.Label lblCiro;
        private System.Windows.Forms.Panel pnlFisSayisi;
        private System.Windows.Forms.Label lblFisSayisiBaslik;
        private System.Windows.Forms.Label lblFisSayisi;
        private System.Windows.Forms.Panel pnlKar;
        private System.Windows.Forms.Label lblKarBaslik;
        private System.Windows.Forms.Label lblKar;
        private System.Windows.Forms.Label lblFisler;
        private System.Windows.Forms.DataGridView dgvFisler;
        private System.Windows.Forms.Label lblFisDetay;
        private System.Windows.Forms.DataGridView dgvFisDetay;
        private System.Windows.Forms.Button btnKapat;
    }
}
