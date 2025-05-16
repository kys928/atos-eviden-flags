using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class HerinneringTextModelMap : ClassMap<HerinneringTextModel>
{
    public HerinneringTextModelMap()
    {
        Map(m => m.HerinneringTextId).Name("HerinneringTextId");
        Map(m => m.HerinneringText).Name("HerinneringText");
        Map(m => m.HerinneringTextBrief).Name("HerinneringTextBrief");
    }
}
