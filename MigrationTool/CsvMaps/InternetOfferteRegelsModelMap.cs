using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class InternetOfferteRegelsModelMap : ClassMap<InternetOfferteRegelsModel>
{
    public InternetOfferteRegelsModelMap()
    {
        Map(m => m.OfferteRegelId).Name("OfferteRegelId");
        Map(m => m.OfferteId).Name("OfferteId");
        Map(m => m.Hoogte).Name("Hoogte");
        Map(m => m.Breedte).Name("Breedte");
        Map(m => m.Aantal).Name("Aantal");
        Map(m => m.Stuksprijs).Name("Stuksprijs");
        Map(m => m.Omschrijving).Name("Omschrijving");
    }
}
