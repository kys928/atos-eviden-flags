using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.MSTests.Managers
{
    public class OrderFlagMastManager : IOrderFlagMastManager
    {
        public List<OrderVlaggenEnMastenModel> FlagMastOrders;

        public OrderFlagMastManager()
        {
            FlagMastOrders = new List<OrderVlaggenEnMastenModel>
            {
                new OrderVlaggenEnMastenModel
                {
                    OrderId = 1,
                    Ordernummer = "ORD1001",
                    Orderdatum = new DateTime(2025, 4, 1),
                    Afleverdatum = new DateTime(2025, 4, 10),
                    KlantId = 1,
                    Betaling = "Factuur",
                    Bevestiging = "Ja",
                    PrijsopgaveId = 201,
                    BTW = 21.0,
                    Bijzonderheden = "Spoedlevering",
                    Notities = "Levering alleen tijdens kantooruren",
                    Geprint = "Ja",
                    Afgeleverd = "Nee",
                    Gefactureerd = "Nee",
                    AfleverAdres = "Straat 1",
                    AfleverWoonplaats = "Amsterdam",
                    AfleverPostcode = "1000AA",
                    AfleverContactpersoon = "Klaas Jansen",
                    AfleverTelefoon = "0612345678",
                    AfleverNaam = "Bedrijf A",
                    WerknemerId = 1,
                    EmailAdres = "klaas@bedrijfa.nl",
                    Contactpersoon = "Klaas Jansen",
                },
                new OrderVlaggenEnMastenModel
                {
                    OrderId = 2,
                    Ordernummer = "ORD1002",
                    Orderdatum = new DateTime(2025, 4, 5),
                    Afleverdatum = new DateTime(2025, 4, 15),
                    KlantId = 2,
                    Betaling = "Contant",
                    Bevestiging = "Nee",
                    PrijsopgaveId = 202,
                    BTW = 9.0,
                    Bijzonderheden = "",
                    Notities = "Extra vlag nodig",
                    Geprint = "Ja",
                    Afgeleverd = "Ja",
                    Gefactureerd = "Ja",
                    AfleverAdres = "Laan 12",
                    AfleverWoonplaats = "Rotterdam",
                    AfleverPostcode = "3000BB",
                    AfleverContactpersoon = "Lisa Vermeer",
                    AfleverTelefoon = "0623456789",
                    AfleverNaam = "Organisatie B",
                    WerknemerId = 2,
                    EmailAdres = "lisa@orgb.nl",
                    Contactpersoon = "Lisa Vermeer",
                },
                new OrderVlaggenEnMastenModel
                {
                    OrderId = 3,
                    Ordernummer = "ORD1003",
                    Orderdatum = new DateTime(2025, 4, 10),
                    Afleverdatum = new DateTime(2025, 4, 20),
                    KlantId = 3,
                    Betaling = "iDeal",
                    Bevestiging = "Ja",
                    PrijsopgaveId = 203,
                    BTW = 21.0,
                    Bijzonderheden = "Levering bij hoofdingang",
                    Notities = "",
                    Geprint = "Nee",
                    Afgeleverd = "Nee",
                    Gefactureerd = "Nee",
                    AfleverAdres = "Ringweg 45",
                    AfleverWoonplaats = "Utrecht",
                    AfleverPostcode = "3500CC",
                    AfleverContactpersoon = "Mark de Boer",
                    AfleverTelefoon = "0634567890",
                    AfleverNaam = "Firma C",
                    WerknemerId = 3,
                    EmailAdres = "mark@firmac.nl",
                    Contactpersoon = "Mark de Boer",
                },
            };
        }

        public async Task<IEnumerable<OrderVlaggenEnMastenModel>> GetAllFlagMastOrders()
        {
            return FlagMastOrders;
        }

        public async Task<IEnumerable<OrderVlaggenEnMastenModel>> GetClientFlagMastOrders(
            int ClientId
        )
        {
            List<OrderVlaggenEnMastenModel> returner = new();
            foreach (OrderVlaggenEnMastenModel x in FlagMastOrders)
            {
                if (ClientId == x.KlantId)
                {
                    returner.Add(x);
                }
            }
            return returner;
        }
    }
}
