using System;

namespace ManavOtomasyonSistemi.Models
{
    public class Urun
    {
        public uint Id { get; set; }
        public string Ad { get; set; }
        public uint KategoriId { get; set; }
        public string Birim { get; set; }          // kg / adet / demet
        public decimal SatisFiyati { get; set; }
        public decimal Stok { get; set; }

        /// <summary>Gorseller klasöründeki dosya adı; görseli yoksa null.</summary>
        public string Gorsel { get; set; }

        /// <summary>Sadece 'kg' ondalıklı miktar alır; adet ve demet tam sayıdır.</summary>
        public bool OndalikliMi => string.Equals(Birim, "kg", StringComparison.OrdinalIgnoreCase);
    }
}
