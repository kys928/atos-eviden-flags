using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class WerknemersModelMap : ClassMap<WerknemersModel>
{
    public WerknemersModelMap()
    {
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.Werknemer).Name("Werknemer");
        Map(m => m.Ondergetekende).Name("Ondergetekende");
        Map(m => m.Admin).Name("Admin");
    }
}
