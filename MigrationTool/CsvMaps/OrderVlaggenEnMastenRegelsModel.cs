using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class OrderVlaggenEnMastenRegelsModelMap : ClassMap<OrderVlaggenEnMastenRegelsModel>
{
    public OrderVlaggenEnMastenRegelsModelMap()
    {
        Map(m => m.OrderRegelId).Name("OrderRegelId");
        Map(m => m.OrderId).Name("OrderId");
        Map(m => m.Artikelnummer).Name("Artikelnummer");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.Hoeveelheid).Name("Hoeveelheid");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Inkoopprijs).Name("Inkoopprijs");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.Sorteervolgorde).Name("Sorteervolgorde");
    }
}
