using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class MyCompanyInformationModelMap : ClassMap<MyCompanyInformationModel>
{
    public MyCompanyInformationModelMap()
    {
        Map(m => m.SetupId).Name("SetupID");
        Map(m => m.SalesTaxRate).Name("SalesTaxRate");
        Map(m => m.CompanyName).Name("CompanyName");
        Map(m => m.Address).Name("Address");
        Map(m => m.City).Name("City");
        Map(m => m.StateOrProvince).Name("StateOrProvince");
        Map(m => m.PostalCode).Name("PostalCode");
        Map(m => m.Country).Name("Country");
        Map(m => m.PhoneNumber).Name("PhoneNumber");
        Map(m => m.FaxNumber).Name("FaxNumber");
        Map(m => m.EmailAdres).Name("e-mail adres");
        Map(m => m.DefaultInvoiceDescription).Name("DefaultInvoiceDescription");
        Map(m => m.Factuurnummer).Name("Factuurnummer");
        Map(m => m.KassaBonnummer).Name("KassaBonnummer");
    }
}
