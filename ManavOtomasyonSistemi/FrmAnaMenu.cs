using System;
using System.Windows.Forms;
using ManavOtomasyonSistemi.Data;
using ManavOtomasyonSistemi.Helpers;
using ManavOtomasyonSistemi.Models;

namespace ManavOtomasyonSistemi
{
    public partial class FrmAnaMenu : Form
    {
        /// <summary>Kullanıcı "Oturumu Kapat" dediyse true; Program giriş ekranına döner.</summary>
        public bool OturumKapatildi { get; private set; }

        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            Text = "Manav Otomasyon Sistemi - " + Oturum.AdSoyad + " (" + Oturum.Rol + ")";
            lblHosgeldin.Text = "Hoş geldiniz, " + Oturum.AdSoyad;
            lblRol.Text = "Yetki: " + Oturum.Rol;

            YetkileriUygula();
        }

        /// <summary>
        /// Yönetici: tüm butonlar ("Kasa ve Raporlar").
        /// Kasiyer : Satış + "Günlük Kasam"; yönetim grubu gizli.
        /// Personel: Satış + Ürün Yönetimi; Kasa ve Raporlar gizli.
        /// </summary>
        private void YetkileriUygula()
        {
            // Oturum.YoneticiMi hem 'Yönetici' (veritabanındaki yazım) hem 'Yonetici' değerini kabul eder.
            bool yonetici = Oturum.YoneticiMi;
            bool urunYetkisi = Oturum.UrunYonetimiAcabilir;

            grpYonetim.Visible = urunYetkisi;
            btnUrunYonetimi.Visible = urunYetkisi;
            btnKullaniciYonetimi.Visible = yonetici;

            btnRaporlar.Visible = Oturum.RaporlariAcabilir;
            btnRaporlar.Text = Oturum.KasiyerMi ? "Günlük Kasam" : "Kasa ve Raporlar";
        }

        private void btnSatis_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSatis())
                frm.ShowDialog(this);
        }

        private void btnKullaniciYonetimi_Click(object sender, EventArgs e)
        {
            if (!Oturum.YoneticiMi) return;   // gizli olsa da ikinci kontrol

            using (var frm = new FrmKullaniciYonetimi())
                frm.ShowDialog(this);
        }

        private void btnUrunYonetimi_Click(object sender, EventArgs e)
        {
            if (!Oturum.UrunYonetimiAcabilir) return;   // gizli olsa da ikinci kontrol

            using (var frm = new FrmUrunYonetimi())
                frm.ShowDialog(this);
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            if (!Oturum.RaporlariAcabilir) return;   // gizli olsa da ikinci kontrol

            using (var frm = new FrmRaporlar())
                frm.ShowDialog(this);
        }

        private void btnOturumuKapat_Click(object sender, EventArgs e)
        {
            OturumKapatildi = true;
            Close();
        }
    }
}
