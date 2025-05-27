using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class WinkelverkoopRegelsModelMap : ClassMap<WinkelverkoopRegelsModel>
{
    public WinkelverkoopRegelsModelMap()
    {
        Map(m => m.WinkelVerkoopRegelId).Name("WinkelVerkoopRegelId");
        Map(m => m.WinkelVerkoopId).Name("WinkelVerkoopId");
        Map(m => m.Artikelnummer).Name("Artikelnummer");
        Map(m => m.Hoeveelheid).Name("Hoeveelheid");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Sorteervolgorde).Name("Sorteervolgorde");
    }
}
