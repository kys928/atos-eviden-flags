using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class MastStokLengteModelMap : ClassMap<MastStokLengteModel>
{
    public MastStokLengteModelMap()
    {
        Map(m => m.MastId).Name("mastId");
        Map(m => m.Lengte).Name("lengte");
    }
}
