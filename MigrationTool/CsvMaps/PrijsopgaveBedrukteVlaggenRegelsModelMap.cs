using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class PrijsopgaveBedrukteVlaggenRegelsModelMap
    : ClassMap<PrijsopgaveBedrukteVlaggenRegelsModel>
{
    public PrijsopgaveBedrukteVlaggenRegelsModelMap()
    {
        Map(m => m.PrijsopgaveRegelId).Name("PrijsopgaveRegelId");
        Map(m => m.PrijsopgaveId).Name("PrijsopgaveId");
        Map(m => m.Formaat).Name("formaat");
        Map(m => m.Type).Name("type");
        Map(m => m.Kleuren).Name("kleuren");
        Map(m => m.Hoeveelheid).Name("hoeveelheid");
        Map(m => m.Prijs).Name("prijs");
        Map(m => m.Inkoopprijs).Name("inkoopprijs");
    }
}
