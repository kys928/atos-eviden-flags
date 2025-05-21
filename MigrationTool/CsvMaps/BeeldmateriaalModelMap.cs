using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class BeeldmateriaalModelMap : ClassMap<BeeldmateriaalModel>
{
    public BeeldmateriaalModelMap()
    {
        Map(m => m.BeeldmateriaalId).Name("BeeldmateriaalId");
        Map(m => m.Beeldmateriaal).Name("Beeldmateriaal");
    }
}
