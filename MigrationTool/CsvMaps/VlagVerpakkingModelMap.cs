using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class VlagVerpakkingModelMap : ClassMap<VlagVerpakkingModel>
{
    public VlagVerpakkingModelMap()
    {
        Map(m => m.VerpakkingId).Name("VerpakkingId");
        Map(m => m.Verpakking).Name("Verpakking");
    }
}
