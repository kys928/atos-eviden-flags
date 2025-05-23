using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class BriefModelMap : ClassMap<BriefModel>
{
    public BriefModelMap()
    {
        Map(m => m.BriefId).Name("BriefId");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.Briefdatum).Name("Briefdatum");
        Map(m => m.BriefTerAttentieVan).Name("BriefTerAttentieVan");
        Map(m => m.Onderwerp).Name("Onderwerp");
        Map(m => m.BriefText).Name("BriefText");
        Map(m => m.WerknemerId).Name("WerknemerId");
    }
}
