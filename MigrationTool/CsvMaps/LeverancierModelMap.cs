using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class LeverancierModelMap : ClassMap<LeverancierModel>
{
    public LeverancierModelMap()
    {
        Map(m => m.LeverancierId).Name("LeverancierId");
        Map(m => m.Naam).Name("Naam");
        Map(m => m.Adres).Name("Adres");
        Map(m => m.Woonplaats).Name("Woonplaats");
        Map(m => m.Postcode).Name("Postcode");
        Map(m => m.Telefoon).Name("Telefoon");
        Map(m => m.Fax).Name("Fax");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.Contactpersoon).Name("Contactpersoon");
        Map(m => m.Notities).Name("Notities");
    }
}
