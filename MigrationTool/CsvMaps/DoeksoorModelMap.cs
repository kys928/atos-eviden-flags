using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class DoeksoortModelMap : ClassMap<DoeksoortModel>
{
    public DoeksoortModelMap()
    {
        Map(m => m.DoeksoortId).Name("DoeksoortId");
        Map(m => m.Doeksoort).Name("Doeksoort");
    }
}
