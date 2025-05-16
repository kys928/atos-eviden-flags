using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class HuurcontractRegelsModelMap : ClassMap<HuurcontractRegelsModel>
{
    public HuurcontractRegelsModelMap()
    {
        Map(m => m.HuurcontractRegelId).Name("HuurcontractRegelId");
        Map(m => m.HuurcontractId).Name("HuurcontractId");
        Map(m => m.Artikelnummer).Name("Artikelnummer");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.Hoeveelheid).Name("Hoeveelheid");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.Sorteervolgorde).Name("Sorteervolgorde");
    }
}
