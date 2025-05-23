using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class VoorraadTextModelMap : ClassMap<VoorraadTextModel>
{
    public VoorraadTextModelMap()
    {
        Map(m => m.VoorraadTextId).Name("VoorraadTextId");
        Map(m => m.VoorraadText).Name("VoorraadText");
    }
}
