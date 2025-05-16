using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class HerinneringModelMap : ClassMap<HerinneringModel>
{
    public HerinneringModelMap()
    {
        Map(m => m.HerinneringId).Name("HerinneringId");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.BriefTerAttentieVan).Name("BriefTerAttentieVan");
        Map(m => m.Herinneringdatum).Name("Herinneringdatum");
        Map(m => m.Onderwerp).Name("Onderwerp");
        Map(m => m.HerinneringText).Name("HerinneringText");
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.FactuurAdres).Name("FactuurAdres");
        Map(m => m.FactuurWoonplaats).Name("FactuurWoonplaats");
        Map(m => m.FactuurPostcode).Name("FactuurPostcode");
        Map(m => m.FactuurNaam).Name("FactuurNaam");
        Map(m => m.EmailAdres).Name("E-mail adres");
    }
}
