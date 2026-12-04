using System.Globalization;

namespace ManavOtomasyonSistemi.Helpers
{
    /// <summary>Türkçe sayı / para biçimlendirme yardımcıları (ondalık ayırıcı virgül).</summary>
    public static class Bicim
    {
        public static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        public static string Para(decimal tutar) => tutar.ToString("N2", Tr) + " ₺";

        /// <summary>kg için 3 ondalık (1,250), adet/demet için tam sayı.</summary>
        public static string Miktar(decimal miktar, bool ondalikli) =>
            miktar.ToString(ondalikli ? "0.000" : "0.###", Tr);
    }
}
