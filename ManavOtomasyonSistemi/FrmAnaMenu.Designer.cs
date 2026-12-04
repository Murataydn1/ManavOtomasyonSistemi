namespace ManavOtomasyonSistemi
{
    partial class FrmAnaMenu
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
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.grpIslemler = new System.Windows.Forms.GroupBox();
            this.btnSatis = new System.Windows.Forms.Button();
            this.grpYonetim = new System.Windows.Forms.GroupBox();
            this.btnKullaniciYonetimi = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnUrunYonetimi = new System.Windows.Forms.Button();
            this.btnOturumuKapat = new System.Windows.Forms.Button();
            this.grpIslemler.SuspendLayout();
            this.grpYonetim.SuspendLayout();
            this.SuspendLayout();
            //
            // lblHosgeldin
            //
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblHosgeldin.Location = new System.Drawing.Point(20, 15);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(500, 35);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Hoş geldiniz";
            //
            // lblRol
            //
            this.lblRol.AutoSize = true;
            this.lblRol.ForeColor = System.Drawing.Color.DimGray;
            this.lblRol.Location = new System.Drawing.Point(23, 52);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(40, 16);
            this.lblRol.TabIndex = 1;
            this.lblRol.Text = "Yetki:";
            //
            // grpIslemler
            //
            this.grpIslemler.Controls.Add(this.btnSatis);
            this.grpIslemler.Controls.Add(this.btnRaporlar);
            this.grpIslemler.Location = new System.Drawing.Point(20, 85);
            this.grpIslemler.Name = "grpIslemler";
            this.grpIslemler.Size = new System.Drawing.Size(240, 220);
            this.grpIslemler.TabIndex = 2;
            this.grpIslemler.TabStop = false;
            this.grpIslemler.Text = "İşlemler";
            //
            // btnSatis
            //
            this.btnSatis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSatis.Location = new System.Drawing.Point(15, 30);
            this.btnSatis.Name = "btnSatis";
            this.btnSatis.Size = new System.Drawing.Size(210, 50);
            this.btnSatis.TabIndex = 0;
            this.btnSatis.Text = "Satış";
            this.btnSatis.UseVisualStyleBackColor = true;
            this.btnSatis.Click += new System.EventHandler(this.btnSatis_Click);
            //
            // grpYonetim
            //
            this.grpYonetim.Controls.Add(this.btnUrunYonetimi);
            this.grpYonetim.Controls.Add(this.btnKullaniciYonetimi);
            this.grpYonetim.Location = new System.Drawing.Point(280, 85);
            this.grpYonetim.Name = "grpYonetim";
            this.grpYonetim.Size = new System.Drawing.Size(240, 220);
            this.grpYonetim.TabIndex = 3;
            this.grpYonetim.TabStop = false;
            this.grpYonetim.Text = "Yönetim";
            //
            // btnKullaniciYonetimi
            //
            this.btnKullaniciYonetimi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKullaniciYonetimi.Location = new System.Drawing.Point(15, 90);
            this.btnKullaniciYonetimi.Name = "btnKullaniciYonetimi";
            this.btnKullaniciYonetimi.Size = new System.Drawing.Size(210, 50);
            this.btnKullaniciYonetimi.TabIndex = 1;
            this.btnKullaniciYonetimi.Text = "Kullanıcı Yönetimi";
            this.btnKullaniciYonetimi.UseVisualStyleBackColor = true;
            this.btnKullaniciYonetimi.Click += new System.EventHandler(this.btnKullaniciYonetimi_Click);
            //
            // btnUrunYonetimi
            //
            this.btnUrunYonetimi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUrunYonetimi.Location = new System.Drawing.Point(15, 30);
            this.btnUrunYonetimi.Name = "btnUrunYonetimi";
            this.btnUrunYonetimi.Size = new System.Drawing.Size(210, 50);
            this.btnUrunYonetimi.TabIndex = 0;
            this.btnUrunYonetimi.Text = "Ürün Yönetimi";
            this.btnUrunYonetimi.UseVisualStyleBackColor = true;
            this.btnUrunYonetimi.Click += new System.EventHandler(this.btnUrunYonetimi_Click);
            //
            // btnRaporlar
            //
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRaporlar.Location = new System.Drawing.Point(15, 90);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(210, 50);
            this.btnRaporlar.TabIndex = 1;
            this.btnRaporlar.Text = "Kasa ve Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            //
            // btnOturumuKapat
            //
            this.btnOturumuKapat.Location = new System.Drawing.Point(380, 325);
            this.btnOturumuKapat.Name = "btnOturumuKapat";
            this.btnOturumuKapat.Size = new System.Drawing.Size(140, 32);
            this.btnOturumuKapat.TabIndex = 4;
            this.btnOturumuKapat.Text = "Oturumu Kapat";
            this.btnOturumuKapat.UseVisualStyleBackColor = true;
            this.btnOturumuKapat.Click += new System.EventHandler(this.btnOturumuKapat_Click);
            //
            // FrmAnaMenu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(540, 375);
            this.Controls.Add(this.btnOturumuKapat);
            this.Controls.Add(this.grpYonetim);
            this.Controls.Add(this.grpIslemler);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.lblHosgeldin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manav Otomasyon Sistemi";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.grpIslemler.ResumeLayout(false);
            this.grpYonetim.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.GroupBox grpIslemler;
        private System.Windows.Forms.Button btnSatis;
        private System.Windows.Forms.GroupBox grpYonetim;
        private System.Windows.Forms.Button btnKullaniciYonetimi;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnUrunYonetimi;
        private System.Windows.Forms.Button btnOturumuKapat;
    }
}
