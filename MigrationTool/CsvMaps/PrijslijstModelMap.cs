using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class PrijslijstModelMap : ClassMap<PrijslijstModel>
{
    public PrijslijstModelMap()
    {
        // Note: No PrijslijstId in CSV, so it will be auto-generated in DB
        Map(m => m.FormaatId).Name("formaatId");
        Map(m => m.Hoeveelheid).Name("hoeveelheid");
        Map(m => m.TypeId).Name("typeid");
        Map(m => m.Kleuren).Name("kleuren");
        Map(m => m.Prijs).Name("prijs");
        Map(m => m.ArtikelCode).Name("artikelCode");
    }
}
