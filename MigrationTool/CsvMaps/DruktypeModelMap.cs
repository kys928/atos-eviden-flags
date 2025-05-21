using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class DruktypeModelMap : ClassMap<DruktypeModel>
{
    public DruktypeModelMap()
    {
        Map(m => m.TypeId).Name("typeId");
        Map(m => m.Type).Name("type");
        Map(m => m.TypeCode).Name("typeCode");
        Map(m => m.Marge).Name("marge");
        Map(m => m.Korting).Name("korting");
        Map(m => m.LeverancierId).Name("LeverancierId");
    }
}
