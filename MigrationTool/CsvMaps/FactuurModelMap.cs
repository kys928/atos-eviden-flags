using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class FactuurModelMap : ClassMap<FactuurModel>
{
    public FactuurModelMap()
    {
        Map(m => m.FactuurId).Name("FactuurId");
        Map(m => m.Factuurnummer).Name("Factuurnummer");
        Map(m => m.Order).Name("Order");
        Map(m => m.Huurcontract).Name("Huurcontract");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.Factuurdatum).Name("Factuurdatum");
        Map(m => m.Vervaldatum).Name("Vervaldatum");
        Map(m => m.Betaling).Name("Betaling");
        Map(m => m.BTW).Name("BTW");
        Map(m => m.Geprint).Name("Geprint");
        Map(m => m.DigitaalGeprint).Name("DigitaalGeprint");
        Map(m => m.FactuurAdres).Name("FactuurAdres");
        Map(m => m.FactuurWoonplaats).Name("FactuurWoonplaats");
        Map(m => m.FactuurPostcode).Name("FactuurPostcode");
        Map(m => m.FactuurContactpersoon).Name("FactuurContactpersoon");
        Map(m => m.FactuurNaam).Name("FactuurNaam");
        Map(m => m.FactuurReferentie).Name("FactuurReferentie");
        Map(m => m.FactuurText).Name("FactuurText");
        Map(m => m.Betaald).Name("Betaald");
        Map(m => m.OpenstaandBedrag).Name("OpenstaandBedrag");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.Contactpersoon).Name("Contactpersoon");
        Map(m => m.BTWnummer).Name("BTWnummer");
        Map(m => m.Verstuurd).Name("Verstuurd");
    }
}
