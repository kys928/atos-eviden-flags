using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class ArtikelsubgroepModelMap : ClassMap<ArtikelsubgroepModel>
{
    public ArtikelsubgroepModelMap()
    {
        Map(m => m.ArtikelsubgroepId).Name("Artikelsubgroep");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.Sorteervolgorde).Name("Sorteervolgorde");
    }
}
