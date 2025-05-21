using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class LevertijdModelMap : ClassMap<LevertijdModel>
{
    public LevertijdModelMap()
    {
        Map(m => m.LevertijdId).Name("LevertijdId");
        Map(m => m.Levertijd).Name("Levertijd");
    }
}
