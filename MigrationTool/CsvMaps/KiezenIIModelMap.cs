using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class KiezenIIModelMap : ClassMap<KiezenIIModel>
{
    public KiezenIIModelMap()
    {
        Map(m => m.Kiezen).Name("Kiezen");
    }
}
