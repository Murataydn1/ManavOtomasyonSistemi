namespace ManavOtomasyonSistemi.Models
{
    public class KasaOzeti
    {
        public decimal Nakit { get; set; }
        public decimal Kart { get; set; }
        public decimal ToplamCiro => Nakit + Kart;
        public int FisSayisi { get; set; }

        /// <summary>Yalnızca yöneticide hesaplanır; kasiyerde null.</summary>
        public decimal? TahminiNetKar { get; set; }
    }
}
