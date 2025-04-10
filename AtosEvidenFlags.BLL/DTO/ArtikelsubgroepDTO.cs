using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class ArtikelsubgroepDTO
    {
        public int ArtikelsubgroepId { get; set; }
        public string Omschrijving { get; set; }
        public int Sorteervolgorde { get; set; }

        public ArtikelsubgroepDTO() { }

        public ArtikelsubgroepDTO(ArtikelsubgroepModel x) {
            ArtikelsubgroepId = x.ArtikelsubgroepId;
            Omschrijving = x.Omschrijving;
            Sorteervolgorde = x.Sorteervolgorde;
        }
    }
}
