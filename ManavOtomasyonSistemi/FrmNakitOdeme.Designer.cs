namespace ManavOtomasyonSistemi
{
    partial class FrmNakitOdeme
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
            this.lblToplamBaslik = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblAlinanBaslik = new System.Windows.Forms.Label();
            this.txtAlinan = new System.Windows.Forms.TextBox();
            this.flpHizliTutarlar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblParaUstuBaslik = new System.Windows.Forms.Label();
            this.lblParaUstu = new System.Windows.Forms.Label();
            this.btnTamam = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblToplamBaslik
            //
            this.lblToplamBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblToplamBaslik.Location = new System.Drawing.Point(20, 12);
            this.lblToplamBaslik.Name = "lblToplamBaslik";
            this.lblToplamBaslik.Size = new System.Drawing.Size(380, 22);
            this.lblToplamBaslik.TabIndex = 0;
            this.lblToplamBaslik.Text = "Ödenecek Tutar";
            //
            // lblToplam
            //
            this.lblToplam.BackColor = System.Drawing.Color.Black;
            this.lblToplam.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold);
            this.lblToplam.ForeColor = System.Drawing.Color.Lime;
            this.lblToplam.Location = new System.Drawing.Point(20, 36);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(380, 52);
            this.lblToplam.TabIndex = 1;
            this.lblToplam.Text = "0,00 ₺";
            this.lblToplam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblAlinanBaslik
            //
            this.lblAlinanBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAlinanBaslik.Location = new System.Drawing.Point(20, 100);
            this.lblAlinanBaslik.Name = "lblAlinanBaslik";
            this.lblAlinanBaslik.Size = new System.Drawing.Size(380, 22);
            this.lblAlinanBaslik.TabIndex = 2;
            this.lblAlinanBaslik.Text = "Müşteriden Alınan Nakit";
            //
            // txtAlinan
            //
            this.txtAlinan.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.txtAlinan.Location = new System.Drawing.Point(20, 124);
            this.txtAlinan.MaxLength = 12;
            this.txtAlinan.Name = "txtAlinan";
            this.txtAlinan.Size = new System.Drawing.Size(380, 47);
            this.txtAlinan.TabIndex = 3;
            this.txtAlinan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAlinan.TextChanged += new System.EventHandler(this.txtAlinan_TextChanged);
            this.txtAlinan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAlinan_KeyPress);
            //
            // flpHizliTutarlar
            //
            this.flpHizliTutarlar.Location = new System.Drawing.Point(20, 180);
            this.flpHizliTutarlar.Name = "flpHizliTutarlar";
            this.flpHizliTutarlar.Size = new System.Drawing.Size(380, 46);
            this.flpHizliTutarlar.TabIndex = 4;
            this.flpHizliTutarlar.WrapContents = false;
            //
            // lblParaUstuBaslik
            //
            this.lblParaUstuBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblParaUstuBaslik.Location = new System.Drawing.Point(20, 236);
            this.lblParaUstuBaslik.Name = "lblParaUstuBaslik";
            this.lblParaUstuBaslik.Size = new System.Drawing.Size(380, 22);
            this.lblParaUstuBaslik.TabIndex = 5;
            this.lblParaUstuBaslik.Text = "Para Üstü";
            //
            // lblParaUstu
            //
            this.lblParaUstu.BackColor = System.Drawing.Color.Honeydew;
            this.lblParaUstu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblParaUstu.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold);
            this.lblParaUstu.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblParaUstu.Location = new System.Drawing.Point(20, 260);
            this.lblParaUstu.Name = "lblParaUstu";
            this.lblParaUstu.Size = new System.Drawing.Size(380, 52);
            this.lblParaUstu.TabIndex = 6;
            this.lblParaUstu.Text = "-";
            this.lblParaUstu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnTamam
            //
            this.btnTamam.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTamam.Enabled = false;
            this.btnTamam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTamam.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnTamam.ForeColor = System.Drawing.Color.White;
            this.btnTamam.Location = new System.Drawing.Point(20, 326);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(250, 50);
            this.btnTamam.TabIndex = 7;
            this.btnTamam.Text = "Satışı Tamamla";
            this.btnTamam.UseVisualStyleBackColor = false;
            this.btnTamam.Click += new System.EventHandler(this.btnTamam_Click);
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIptal.Location = new System.Drawing.Point(280, 326);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(120, 50);
            this.btnIptal.TabIndex = 8;
            this.btnIptal.Text = "Vazgeç";
            this.btnIptal.UseVisualStyleBackColor = true;
            //
            // FrmNakitOdeme
            //
            this.AcceptButton = this.btnTamam;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(420, 392);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.lblParaUstu);
            this.Controls.Add(this.lblParaUstuBaslik);
            this.Controls.Add(this.flpHizliTutarlar);
            this.Controls.Add(this.txtAlinan);
            this.Controls.Add(this.lblAlinanBaslik);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lblToplamBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmNakitOdeme";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nakit Ödeme";
            this.Load += new System.EventHandler(this.FrmNakitOdeme_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblToplamBaslik;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Label lblAlinanBaslik;
        private System.Windows.Forms.TextBox txtAlinan;
        private System.Windows.Forms.FlowLayoutPanel flpHizliTutarlar;
        private System.Windows.Forms.Label lblParaUstuBaslik;
        private System.Windows.Forms.Label lblParaUstu;
        private System.Windows.Forms.Button btnTamam;
        private System.Windows.Forms.Button btnIptal;
    }
}
