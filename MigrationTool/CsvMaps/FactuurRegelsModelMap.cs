using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class FactuurRegelsModelMap : ClassMap<FactuurRegelsModel>
{
    public FactuurRegelsModelMap()
    {
        Map(m => m.FactuurregelId).Name("FactuurregelId");
        Map(m => m.FactuurId).Name("FactuurId");
        Map(m => m.Artikelnummer).Name("Artikelnummer");
        Map(m => m.Hoeveelheid).Name("Hoeveelheid");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Sorteervolgorde).Name("Sorteervolgorde");
    }
}
