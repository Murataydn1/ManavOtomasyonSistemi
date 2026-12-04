using System;
using System.Data;
using ManavOtomasyonSistemi.Models;
using ManavOtomasyonSistemi.Repositories;

namespace ManavOtomasyonSistemi.Services
{
    /// <summary>
    /// Kasa ve rapor ekranının servis katmanı. Rol kısıtları (kasiyer yalnızca
    /// bugün ve kendi satışları) RaporRepository'de sorgu seviyesinde uygulanır.
    /// </summary>
    public static class RaporService
    {
        public static KasaOzeti KasaOzetiGetir(DateTime baslangic, DateTime bitis) =>
            RaporRepository.KasaOzetiGetir(baslangic, bitis);

        public static DataTable FisleriGetir(DateTime baslangic, DateTime bitis) =>
            RaporRepository.FisleriGetir(baslangic, bitis);

        public static DataTable FisDetayiGetir(uint satisId) =>
            RaporRepository.FisDetayiGetir(satisId);
    }
}
