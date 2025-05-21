using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class KiezenModelMap : ClassMap<KiezenModel>
{
    public KiezenModelMap()
    {
        Map(m => m.Kiezen).Name("Kiezen");
    }
}
