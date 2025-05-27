using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class OrderBedrukteVlaggenRegelsModelMap : ClassMap<OrderBedrukteVlaggenRegelsModel>
{
    public OrderBedrukteVlaggenRegelsModelMap()
    {
        Map(m => m.OrderRegelId).Name("OrderRegelId");
        Map(m => m.OrderId).Name("OrderId");
        Map(m => m.Formaat).Name("Formaat");
        Map(m => m.Type).Name("Type");
        Map(m => m.Kleuren).Name("Kleuren");
        Map(m => m.Afbeelding).Name("Afbeelding");
        Map(m => m.Hoeveelheid).Name("Hoeveelheid");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Inkoopprijs).Name("Inkoopprijs");
        Map(m => m.BTW).Name("BTW");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.ExtraLevering).Name("ExtraLevering");
        Map(m => m.ExtraLeveringPrijs).Name("ExtraLeveringPrijs");
    }
}
