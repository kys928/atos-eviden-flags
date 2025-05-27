using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class OrderBevestigingModelMap : ClassMap<OrderBevestigingModel>
{
    public OrderBevestigingModelMap()
    {
        Map(m => m.BevestigingId).Name("BevestigingId");
        Map(m => m.Bevestiging).Name("Bevestiging");
    }
}
