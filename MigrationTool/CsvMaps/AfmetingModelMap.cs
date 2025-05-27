using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class AfmetingModelMap : ClassMap<AfmetingModel>
{
    public AfmetingModelMap()
    {
        Map(m => m.FormaatId).Name("formaatId");
        Map(m => m.Formaat).Name("formaat");
    }
}
