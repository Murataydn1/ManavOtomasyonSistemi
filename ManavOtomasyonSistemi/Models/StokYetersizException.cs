using System;
using System.Collections.Generic;

namespace ManavOtomasyonSistemi.Models
{
    /// <summary>Satış anında stoğu yetmeyen ürünler.</summary>
    public class StokYetersizException : Exception
    {
        public IReadOnlyList<string> Eksikler { get; }

        public StokYetersizException(IReadOnlyList<string> eksikler)
            : base("Stok yetersiz:\n" + string.Join("\n", eksikler))
        {
            Eksikler = eksikler;
        }
    }
}
