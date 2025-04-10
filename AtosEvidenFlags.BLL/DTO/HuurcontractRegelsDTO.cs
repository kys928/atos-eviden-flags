using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HuurcontractRegelsDTO
    {
        public int HuurcontractRegelId { get; private set; }
        public int HuurcontractId { get; private set; }
        public string Artikelnummer { get; private set; }
        public string Omschrijving { get; private set; }
        public int Hoeveelheid { get; private set; }
        public double Prijs { get; private set; }
        public string Notities { get; private set; }
        public int Sorteervolgorde { get; private set; }

        public HuurcontractRegelsDTO() { }
        public HuurcontractRegelsDTO(HuurcontractRegelsModel x) {
            HuurcontractRegelId = x.HuurcontractRegelId;
            HuurcontractId = x.HuurcontractId;
            Artikelnummer = x.Artikelnummer;
            Omschrijving = x.Omschrijving;
            Hoeveelheid = x.Hoeveelheid;
            Prijs = x.Prijs;
            Notities = x.Notities;
            Sorteervolgorde = x.Sorteervolgorde;
        }
    }
}
