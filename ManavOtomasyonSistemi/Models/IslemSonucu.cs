namespace ManavOtomasyonSistemi.Models
{
    /// <summary>
    /// Doğrulama ve servis işlemlerinin sonucu. Başarısızsa Mesaj kullanıcıya gösterilir;
    /// Alan, formun hangi kutuya odaklanacağını bildirir (boş olabilir).
    /// </summary>
    public class IslemSonucu
    {
        public bool Basarili { get; private set; }
        public string Mesaj { get; private set; }
        public string Alan { get; private set; }

        public static IslemSonucu Tamam() => new IslemSonucu { Basarili = true };

        public static IslemSonucu Hata(string mesaj, string alan = null) =>
            new IslemSonucu { Basarili = false, Mesaj = mesaj, Alan = alan };
    }
}
