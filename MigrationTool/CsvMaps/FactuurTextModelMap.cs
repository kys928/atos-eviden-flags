using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class FactuurTextModelMap : ClassMap<FactuurTextModel>
{
    public FactuurTextModelMap()
    {
        Map(m => m.FactuurTextId).Name("FactuurTextId");
        Map(m => m.FactuurText).Name("FactuurText");
    }
}
