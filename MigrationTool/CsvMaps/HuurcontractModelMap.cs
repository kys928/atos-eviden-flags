using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class HuurcontractModelMap : ClassMap<HuurcontractModel>
{
    public HuurcontractModelMap()
    {
        Map(m => m.HuurcontractId).Name("HuurcontractId");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.HurenVanaf).Name("Huren vanaf");
        Map(m => m.HurenTot).Name("Huren tot");
        Map(m => m.Orderdatum).Name("Orderdatum");
        Map(m => m.Referentie).Name("Referentie");
        Map(m => m.Acceptatie).Name("Acceptatie");
        Map(m => m.BTW).Name("BTW");
        Map(m => m.Betaling).Name("Betaling");
        Map(m => m.Bijzonderheden).Name("Bijzonderheden");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.Geprint).Name("Geprint");
        Map(m => m.Afgeleverd).Name("Afgeleverd");
        Map(m => m.Gefactureerd).Name("Gefactureerd");
        Map(m => m.AfleverAdres).Name("AfleverAdres");
        Map(m => m.AfleverWoonplaats).Name("AfleverWoonplaats");
        Map(m => m.AfleverPostcode).Name("AfleverPostcode");
        Map(m => m.AfleverContactpersoon).Name("AfleverContactpersoon");
        Map(m => m.AfleverTelefoon).Name("AfleverTelefoon");
        Map(m => m.AfleverNaam).Name("AfleverNaam");
        Map(m => m.OfferteInfo).Name("Offerte info");
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.ContactPersoon).Name("Contactpersoon");
    }
}
