using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class OrderVlaggenEnMastenRegelsDTO
    {
        public int OrderRegelId { get; set; }
        public int OrderId { get; set; }
        public string Artikelnummer { get; set; }
        public string Omschrijving { get; set; }
        public int Hoeveelheid { get; set; }
        public decimal Prijs { get; set; }
        public decimal Inkoopprijs { get; set; }
        public string Notities { get; set; }
        public int Sorteervolgorde { get; set; }

        public OrderVlaggenEnMastenRegelsDTO() { }

        public OrderVlaggenEnMastenRegelsDTO(OrderVlaggenEnMastenRegelsModel x)
        {
            OrderRegelId = x.OrderRegelId;
            OrderId = x.OrderId;
            Artikelnummer = x.Artikelnummer;
            Omschrijving = x.Omschrijving;
            Hoeveelheid = x.Hoeveelheid;
            Prijs = x.Prijs;
            Inkoopprijs = x.Inkoopprijs;
            Notities = x.Notities;
            Sorteervolgorde = x.Sorteervolgorde;
        }
    }
}
