using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class OrderBetalingModelMap : ClassMap<OrderBetalingModel>
{
    public OrderBetalingModelMap()
    {
        Map(m => m.BetalingId).Name("BetalingId");
        Map(m => m.Betaling).Name("Betaling");
    }
}
