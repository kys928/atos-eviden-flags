using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class VlagformaatModelMap : ClassMap<VlagformaatModel>
{
    public VlagformaatModelMap()
    {
        Map(m => m.FormaatId).Name("formaatId");
        Map(m => m.Formaat).Name("formaat");
    }
}
