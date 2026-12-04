namespace ManavOtomasyonSistemi
{
    partial class FrmKullaniciYonetimi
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
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.chkPasifleriGoster = new System.Windows.Forms.CheckBox();
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.lblMod = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifreBilgi = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnDurum = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnYetkiSil = new System.Windows.Forms.Button();
            this.btnKisiSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            this.grpBilgiler.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvKullanicilar
            //
            this.dgvKullanicilar.AllowUserToAddRows = false;
            this.dgvKullanicilar.AllowUserToDeleteRows = false;
            this.dgvKullanicilar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKullanicilar.BackgroundColor = System.Drawing.Color.White;
            this.dgvKullanicilar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKullanicilar.Location = new System.Drawing.Point(15, 45);
            this.dgvKullanicilar.MultiSelect = false;
            this.dgvKullanicilar.Name = "dgvKullanicilar";
            this.dgvKullanicilar.ReadOnly = true;
            this.dgvKullanicilar.RowHeadersVisible = false;
            this.dgvKullanicilar.RowHeadersWidth = 51;
            this.dgvKullanicilar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKullanicilar.Size = new System.Drawing.Size(600, 420);
            this.dgvKullanicilar.TabIndex = 1;
            this.dgvKullanicilar.SelectionChanged += new System.EventHandler(this.dgvKullanicilar_SelectionChanged);
            //
            // chkPasifleriGoster
            //
            this.chkPasifleriGoster.AutoSize = true;
            this.chkPasifleriGoster.Checked = true;
            this.chkPasifleriGoster.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPasifleriGoster.Location = new System.Drawing.Point(15, 15);
            this.chkPasifleriGoster.Name = "chkPasifleriGoster";
            this.chkPasifleriGoster.Size = new System.Drawing.Size(175, 20);
            this.chkPasifleriGoster.TabIndex = 0;
            this.chkPasifleriGoster.Text = "Pasif kullanıcıları göster";
            this.chkPasifleriGoster.UseVisualStyleBackColor = true;
            this.chkPasifleriGoster.CheckedChanged += new System.EventHandler(this.chkPasifleriGoster_CheckedChanged);
            //
            // grpBilgiler
            //
            this.grpBilgiler.Controls.Add(this.lblMod);
            this.grpBilgiler.Controls.Add(this.lblAdSoyad);
            this.grpBilgiler.Controls.Add(this.txtAdSoyad);
            this.grpBilgiler.Controls.Add(this.lblKullaniciAdi);
            this.grpBilgiler.Controls.Add(this.txtKullaniciAdi);
            this.grpBilgiler.Controls.Add(this.lblSifre);
            this.grpBilgiler.Controls.Add(this.txtSifre);
            this.grpBilgiler.Controls.Add(this.lblSifreBilgi);
            this.grpBilgiler.Controls.Add(this.lblRol);
            this.grpBilgiler.Controls.Add(this.cmbRol);
            this.grpBilgiler.Controls.Add(this.btnYeni);
            this.grpBilgiler.Controls.Add(this.btnEkle);
            this.grpBilgiler.Controls.Add(this.btnGuncelle);
            this.grpBilgiler.Controls.Add(this.btnDurum);
            this.grpBilgiler.Controls.Add(this.btnYetkiSil);
            this.grpBilgiler.Controls.Add(this.btnKisiSil);
            this.grpBilgiler.Location = new System.Drawing.Point(630, 39);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(290, 426);
            this.grpBilgiler.TabIndex = 2;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Kullanıcı Bilgileri";
            //
            // lblMod
            //
            this.lblMod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMod.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblMod.Location = new System.Drawing.Point(15, 25);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(260, 20);
            this.lblMod.TabIndex = 0;
            this.lblMod.Text = "Yeni kullanıcı";
            //
            // lblAdSoyad
            //
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(15, 55);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(70, 16);
            this.lblAdSoyad.TabIndex = 1;
            this.lblAdSoyad.Text = "Ad Soyad:";
            //
            // txtAdSoyad
            //
            this.txtAdSoyad.Location = new System.Drawing.Point(15, 75);
            this.txtAdSoyad.MaxLength = 100;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(260, 22);
            this.txtAdSoyad.TabIndex = 2;
            //
            // lblKullaniciAdi
            //
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(15, 107);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(85, 16);
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.Location = new System.Drawing.Point(15, 127);
            this.txtKullaniciAdi.MaxLength = 50;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(260, 22);
            this.txtKullaniciAdi.TabIndex = 4;
            //
            // lblSifre
            //
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(15, 159);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(37, 16);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre:";
            //
            // txtSifre
            //
            this.txtSifre.Location = new System.Drawing.Point(15, 179);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(260, 22);
            this.txtSifre.TabIndex = 6;
            this.txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifreBilgi
            //
            this.lblSifreBilgi.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSifreBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblSifreBilgi.Location = new System.Drawing.Point(15, 203);
            this.lblSifreBilgi.Name = "lblSifreBilgi";
            this.lblSifreBilgi.Size = new System.Drawing.Size(260, 18);
            this.lblSifreBilgi.TabIndex = 7;
            this.lblSifreBilgi.Text = "Boş bırakılırsa şifre değişmez.";
            this.lblSifreBilgi.Visible = false;
            //
            // lblRol
            //
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(15, 225);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(31, 16);
            this.lblRol.TabIndex = 8;
            this.lblRol.Text = "Rol:";
            //
            // cmbRol
            //
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.FormattingEnabled = true;
            this.cmbRol.Location = new System.Drawing.Point(15, 245);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(260, 24);
            this.cmbRol.TabIndex = 9;
            //
            // btnYeni
            //
            this.btnYeni.Location = new System.Drawing.Point(15, 290);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(125, 36);
            this.btnYeni.TabIndex = 10;
            this.btnYeni.Text = "Yeni / Temizle";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            //
            // btnEkle
            //
            this.btnEkle.BackColor = System.Drawing.Color.ForestGreen;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(150, 290);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(125, 36);
            this.btnEkle.TabIndex = 11;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(15, 336);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(125, 36);
            this.btnGuncelle.TabIndex = 12;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // btnDurum
            //
            this.btnDurum.ForeColor = System.Drawing.Color.Firebrick;
            this.btnDurum.Location = new System.Drawing.Point(150, 336);
            this.btnDurum.Name = "btnDurum";
            this.btnDurum.Size = new System.Drawing.Size(125, 36);
            this.btnDurum.TabIndex = 13;
            this.btnDurum.Text = "Pasif Yap";
            this.btnDurum.UseVisualStyleBackColor = true;
            this.btnDurum.Click += new System.EventHandler(this.btnDurum_Click);
            //
            // btnYetkiSil
            //
            this.btnYetkiSil.BackColor = System.Drawing.Color.Firebrick;
            this.btnYetkiSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYetkiSil.ForeColor = System.Drawing.Color.White;
            this.btnYetkiSil.Location = new System.Drawing.Point(15, 382);
            this.btnYetkiSil.Name = "btnYetkiSil";
            this.btnYetkiSil.Size = new System.Drawing.Size(125, 36);
            this.btnYetkiSil.TabIndex = 14;
            this.btnYetkiSil.Text = "Yetkilerini Sil";
            this.btnYetkiSil.UseVisualStyleBackColor = false;
            this.btnYetkiSil.Click += new System.EventHandler(this.btnYetkiSil_Click);
            //
            // btnKisiSil
            //
            this.btnKisiSil.BackColor = System.Drawing.Color.DarkRed;
            this.btnKisiSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKisiSil.ForeColor = System.Drawing.Color.White;
            this.btnKisiSil.Location = new System.Drawing.Point(150, 382);
            this.btnKisiSil.Name = "btnKisiSil";
            this.btnKisiSil.Size = new System.Drawing.Size(125, 36);
            this.btnKisiSil.TabIndex = 15;
            this.btnKisiSil.Text = "Kişiyi Sil";
            this.btnKisiSil.UseVisualStyleBackColor = false;
            this.btnKisiSil.Click += new System.EventHandler(this.btnKisiSil_Click);
            //
            // btnKapat
            //
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(795, 475);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(125, 32);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            //
            // FrmKullaniciYonetimi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(935, 520);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.grpBilgiler);
            this.Controls.Add(this.chkPasifleriGoster);
            this.Controls.Add(this.dgvKullanicilar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmKullaniciYonetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kullanıcı Yönetimi";
            this.Load += new System.EventHandler(this.FrmKullaniciYonetimi_Load);
            this.Shown += new System.EventHandler(this.FrmKullaniciYonetimi_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.CheckBox chkPasifleriGoster;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifreBilgi;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnDurum;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnYetkiSil;
        private System.Windows.Forms.Button btnKisiSil;
    }
}
