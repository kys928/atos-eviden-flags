using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class LeveringModelMap : ClassMap<LeveringModel>
{
    public LeveringModelMap()
    {
        Map(m => m.LeveringId).Name("LeveringId");
        Map(m => m.Levering).Name("Levering");
    }
}
