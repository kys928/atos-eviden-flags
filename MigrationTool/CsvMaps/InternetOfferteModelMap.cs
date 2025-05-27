using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class InternetOfferteModelMap : ClassMap<InternetOfferteModel>
{
    public InternetOfferteModelMap()
    {
        Map(m => m.OfferteId).Name("OfferteId");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.DatumOfferte).Name("Datum offerte");
        Map(m => m.Afwerking).Name("Afwerking");
        Map(m => m.Verpakking).Name("Verpakking");
        Map(m => m.Levertijd).Name("Levertijd");
        Map(m => m.Geprint).Name("Geprint");
        Map(m => m.Bijzonderheden).Name("Bijzonderheden");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.Betaling).Name("Betaling");
        Map(m => m.Contactpersoon).Name("Contactpersoon");
    }
}
