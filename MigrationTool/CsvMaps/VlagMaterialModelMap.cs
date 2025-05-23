using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class VlagMaterialModelMap : ClassMap<VlagMaterialModel>
{
    public VlagMaterialModelMap()
    {
        Map(m => m.MateriaalId).Name("MateriaalId");
        Map(m => m.Materiaal).Name("Materiaal");
    }
}
