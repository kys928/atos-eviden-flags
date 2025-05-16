using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class FactuurRegelsDTO
    {
        public int? FactuurregelId { get; private set; }
        public int? FactuurId { get; private set; }
        public string Artikelnummer { get; private set; }
        public int? Hoeveelheid { get; private set; }
        public string Omschrijving { get; private set; }
        public double? Prijs { get; private set; }
        public int? Sorteervolgorde { get; private set; }

        public FactuurRegelsDTO() { }

        public FactuurRegelsDTO(FactuurRegelsModel x)
        {
            FactuurregelId = x.FactuurregelId;
            FactuurId = x.FactuurId;
            Artikelnummer = x.Artikelnummer;
            Hoeveelheid = x.Hoeveelheid;
            Omschrijving = x.Omschrijving;
            Prijs = x.Prijs;
            Sorteervolgorde = x.Sorteervolgorde;
        }
    }
}
