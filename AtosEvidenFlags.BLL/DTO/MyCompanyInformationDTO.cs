using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class MyCompanyInformationDTO
    {
        public int SetupId { get; private set; }
        public double SalesTaxRate { get; private set; }
        public string CompanyName { get; private set; }
        public string Address { get; private set; }
        public string City { get; private set; }
        public string StateOrProvince { get; private set; }
        public string PostalCode { get; private set; }
        public string Country { get; private set; }
        public string PhoneNumber { get; private set; }
        public string FaxNumber { get; private set; }
        public string EmailAdres { get; private set; }
        public string DefaultInvoiceDescription { get; private set; }
        public int Factuurnummer { get; private set; }
        public int KassaBonnummer { get; private set; }

        public MyCompanyInformationDTO() { }
        public MyCompanyInformationDTO(MyCompanyInformationModel x) {
            SetupId = x.SetupId;
            SalesTaxRate = x.SalesTaxRate;
            CompanyName = x.CompanyName;
            Address = x.Address;
            City = x.City;
            StateOrProvince = x.StateOrProvince;
            PostalCode = x.PostalCode;
            Country = x.Country;
            PhoneNumber = x.PhoneNumber;
            FaxNumber = x.FaxNumber;
            EmailAdres = x.EmailAdres;
            DefaultInvoiceDescription = x.DefaultInvoiceDescription;
            Factuurnummer = x.Factuurnummer;
            KassaBonnummer = x.KassaBonnummer;
        }
    }
}
