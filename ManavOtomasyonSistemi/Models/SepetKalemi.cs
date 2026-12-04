using System;

namespace ManavOtomasyonSistemi.Models
{
    public class SepetKalemi
    {
        public uint UrunId { get; set; }
        public string UrunAdi { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal AraToplam => Math.Round(Miktar * BirimFiyat, 2, MidpointRounding.AwayFromZero);
    }
}
