using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class KlantModelMap : ClassMap<KlantModel>
{
    public KlantModelMap()
    {
        Map(m => m.KlantId).Name("Klantid");
        Map(m => m.Naam).Name("Naam");
        Map(m => m.Adres).Name("Adres");
        Map(m => m.Woonplaats).Name("Woonplaats");
        Map(m => m.Postcode).Name("Postcode");
        Map(m => m.Telefoon).Name("Telefoon");
        Map(m => m.Fax).Name("Fax");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.Contactpersoon).Name("Contactpersoon");
        Map(m => m.BTWnummer).Name("BTWnummer");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.Debiteurnummer).Name("Debiteurnummer");
        Map(m => m.FactuurNaam).Name("FactuurNaam");
        Map(m => m.FactuurAdres).Name("FactuurAdres");
        Map(m => m.FactuurWoonplaats).Name("FactuurWoonplaats");
        Map(m => m.FactuurPostcode).Name("FactuurPostcode");
        Map(m => m.FactuurContactpersoon).Name("FactuurContactpersoon");
        Map(m => m.NotitiesContactpersoon).Name("NotitiesContactpersoon");
        Map(m => m.GevondenIn).Name("GevondenIn");
        Map(m => m.FactuurEmail).Name("FactuurEmail");
        Map(m => m.Geblokkeerd).Name("Geblokkeerd");
    }
}
