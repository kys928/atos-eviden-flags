using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AtosEvidenFlags.MSTests
{
    public class FactuurManager : IFactuurManager
    {
        public List<FactuurModel> facturen;

        public FactuurManager()
        {
            facturen = new List<FactuurModel>
            {
                new FactuurModel
                {
                    FactuurId = 1,
                    Factuurnummer = 1001,
                    Order = 2001,
                    Huurcontract = 3001,
                    KlantId = 1,
                    Factuurdatum = new DateTime(2025, 4, 1),
                    Vervaldatum = new DateTime(2025, 4, 30),
                    Betaling = "Overboeking",
                    BTW = 21.0,
                    Geprint = false,
                    DigitaalGeprint = true,
                    FactuurAdres = "Invoice Street 1",
                    FactuurWoonplaats = "Amsterdam",
                    FactuurPostcode = "1000AA",
                    FactuurContactpersoon = "John Doe",
                    FactuurNaam = "Sample Invoice 1001",
                    FactuurReferentie = "Ref-1001",
                    FactuurText = "Thank you for your purchase.",
                    Betaald = false,
                    OpenstaandBedrag = 500.00m,
                    EmailAdres = "johndoe@example.com",
                    Contactpersoon = "Jane Doe",
                    BTWnummer = "NL123456789B01",
                    Verstuurd = false
                },
                new FactuurModel
                {
                    FactuurId = 2,
                    Factuurnummer = 1002,
                    Order = 2002,
                    Huurcontract = 3002,
                    KlantId = 2,
                    Factuurdatum = new DateTime(2025, 5, 10),
                    Vervaldatum = new DateTime(2025, 5, 31),
                    Betaling = "Creditcard",
                    BTW = 21.0,
                    Geprint = true,
                    DigitaalGeprint = false,
                    FactuurAdres = "Invoice Street 2",
                    FactuurWoonplaats = "Rotterdam",
                    FactuurPostcode = "2000BB",
                    FactuurContactpersoon = "Alice Smith",
                    FactuurNaam = "Sample Invoice 1002",
                    FactuurReferentie = "Ref-1002",
                    FactuurText = "Payment due within 30 days.",
                    Betaald = false,
                    OpenstaandBedrag = 750.00m,
                    EmailAdres = "alice@example.com",
                    Contactpersoon = "Bob Smith",
                    BTWnummer = "NL123456789B02",
                    Verstuurd = false
                },
                new FactuurModel
                {
                    FactuurId = 3,
                    Factuurnummer = 1003,
                    Order = 2003,
                    Huurcontract = 3003,
                    KlantId = 3,
                    Factuurdatum = new DateTime(2025, 6, 5),
                    Vervaldatum = new DateTime(2025, 6, 30),
                    Betaling = "Overboeking",
                    BTW = 9.0,
                    Geprint = false,
                    DigitaalGeprint = true,
                    FactuurAdres = "Invoice Street 3",
                    FactuurWoonplaats = "Utrecht",
                    FactuurPostcode = "3000CC",
                    FactuurContactpersoon = "Bob Johnson",
                    FactuurNaam = "Sample Invoice 1003",
                    FactuurReferentie = "Ref-1003",
                    FactuurText = "Please contact for payment arrangements.",
                    Betaald = false,
                    OpenstaandBedrag = 500.00m,
                    EmailAdres = "bobjohnson@example.com",
                    Contactpersoon = "Carol Johnson",
                    BTWnummer = "NL123456789B03",
                    Verstuurd = true
                }
            };
        }

        public FactuurModel? GetFactuurById(int factuurId)
        {
            return facturen.FirstOrDefault(f => f.FactuurId == factuurId);
        }

        public void AddFactuur(FactuurModel factuur)
        {
            facturen.Add(factuur);
        }
    }
}