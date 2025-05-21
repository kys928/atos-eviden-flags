using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public sealed class PrijsopgaveBedrukteVlaggenModelMap : ClassMap<PrijsopgaveBedrukteVlaggenModel>
{
    public PrijsopgaveBedrukteVlaggenModelMap()
    {
        Map(m => m.PrijsopgaveId).Name("PrijsopgaveId");
        Map(m => m.Afwerking).Name("Afwerking");
        Map(m => m.Bijzonderheden).Name("Bijzonderheden");
        Map(m => m.DatumPrijsopgave).Name("Datum prijsopgave");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.Levertijd).Name("Levertijd");
        Map(m => m.Materiaal).Name("Materiaal");
        Map(m => m.Verpakking).Name("Verpakking");
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.BTW).Name("BTW");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.Geprint).Name("Geprint");
        Map(m => m.OfferteInfo).Name("Offerte info");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.Contactpersoon).Name("Contactpersoon");
    }
}
