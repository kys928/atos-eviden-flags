using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class ReferentieTextModelMap : ClassMap<ReferentieTextModel>
{
    public ReferentieTextModelMap()
    {
        Map(m => m.ReferentieId).Name("referentieId");
        Map(m => m.ReferentieText).Name("referentieText");
    }
}
