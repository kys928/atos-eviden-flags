using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class PrijsopgaveVlaggenEnMastenRegelsModelMap
    : ClassMap<PrijsopgaveVlaggenEnMastenRegelsModel>
{
    public PrijsopgaveVlaggenEnMastenRegelsModelMap()
    {
        Map(m => m.PrijsopgaveRegelId).Name("PrijsopgaveRegelId");
        Map(m => m.PrijsopgaveId).Name("PrijsopgaveId");
        Map(m => m.Hoeveelheid).Name("Hoeveelheid");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Artikelnummer).Name("Artikelnummer");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.Inkoopprijs).Name("inkoopprijs");
        Map(m => m.Sorteervolgorde).Name("Sorteervolgorde");
    }
}
