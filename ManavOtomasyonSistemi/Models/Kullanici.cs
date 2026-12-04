namespace ManavOtomasyonSistemi.Models
{
    /// <summary>"kullanicilar" tablosundaki bir kayıt (şifre sütunları hariç).</summary>
    public class Kullanici
    {
        public uint Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string AdSoyad { get; set; }
        public string Rol { get; set; }
        public bool AktifMi { get; set; }
    }
}
