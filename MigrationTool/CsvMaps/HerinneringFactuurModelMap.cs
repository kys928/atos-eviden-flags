using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class HerinneringFactuurModelMap : ClassMap<HerinneringFactuurModel>
{
    public HerinneringFactuurModelMap()
    {
        Map(m => m.HerinneringId).Name("HerinneringId");
        Map(m => m.FactuurId).Name("FactuurId");
        Map(m => m.OpenstaandBedrag).Name("OpenstaandBedrag");
        Map(m => m.FactuurBedrag).Name("FactuurBedrag");
    }
}
