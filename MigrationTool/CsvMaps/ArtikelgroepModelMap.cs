using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class ArtikelgroepModelMap : ClassMap<ArtikelgroepModel>
{
    public ArtikelgroepModelMap()
    {
        Map(m => m.ArtikelGroepId).Name("Artikel groep");
        Map(m => m.Omschrijving).Name("Omschrijving");
    }
}
