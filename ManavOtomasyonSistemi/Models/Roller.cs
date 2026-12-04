namespace ManavOtomasyonSistemi.Models
{
    /// <summary>Uygulamadaki roller. Veritabanındaki "rol" sütununa bu metinler yazılır.</summary>
    public static class Roller
    {
        public const string Yonetici = "Yönetici";
        public const string Kasiyer = "Kasiyer";
        public const string Personel = "Personel";

        /// <summary>Yetkileri silinmiş hesap. Kayıt durur ama giriş yapamaz; listede seçilemez rol.</summary>
        public const string Yetkisiz = "Yetkisiz";

        public static readonly string[] Tumu = { Kasiyer, Personel, Yonetici };

        /// <summary>'Yönetici' ve eski/ASCII yazımı 'Yonetici' ikisini de yönetici sayar.</summary>
        public static bool YoneticiMi(string rol) =>
            rol == Yonetici || rol == "Yonetici";
    }
}
