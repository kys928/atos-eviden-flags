using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.MSTests;

public class ClientManager : IClientManager
{
    public List<KlantModel> clients;

    public ClientManager()
    {
        clients = new List<KlantModel>
        {
            new KlantModel
            {
                KlantId = 1,
                Naam = "John Doe",
                Adres = "Main Street 1",
                Woonplaats = "Amsterdam",
                Postcode = "1000AA",
                Telefoon = "0112233445",
                Fax = "0112233445",
                EmailAdres = "johndoe@example.com",
                Contactpersoon = "Jane Doe",
                BTWnummer = "NL123456789B01",
                Notities = "Employee of the year",
                Debiteurnummer = 1001,
                FactuurNaam = "John Invoice",
                FactuurAdres = "Invoice Street 1",
                FactuurWoonplaats = "Amsterdam",
                FactuurPostcode = "1000BB",
                FactuurContactpersoon = "Janet Doe",
                NotitiesContactpersoon = "Good contact",
                GevondenIn = "Google",
                FactuurEmail = "invoice.john@example.com",
                Geblokkeerd = "No",
            },
            new KlantModel
            {
                KlantId = 2,
                Naam = "Alice Smith",
                Adres = "Second Street 2",
                Woonplaats = "Rotterdam",
                Postcode = "2000AB",
                Telefoon = "0112233446",
                Fax = "0112233446",
                EmailAdres = "alicesmith@example.com",
                Contactpersoon = "Bob Smith",
                BTWnummer = "NL123456789B02",
                Notities = "Senior Developer",
                Debiteurnummer = 1002,
                FactuurNaam = "Alice Invoice",
                FactuurAdres = "Invoice Street 2",
                FactuurWoonplaats = "Rotterdam",
                FactuurPostcode = "2000BB",
                FactuurContactpersoon = "Bob Smith",
                NotitiesContactpersoon = "Reliable contact",
                GevondenIn = "LinkedIn",
                FactuurEmail = "invoice.alice@example.com",
                Geblokkeerd = "No",
            },
            new KlantModel
            {
                KlantId = 3,
                Naam = "Bob Johnson",
                Adres = "Third Street 3",
                Woonplaats = "Utrecht",
                Postcode = "3000AC",
                Telefoon = "0112233447",
                Fax = "0112233447",
                EmailAdres = "bobjohnson@example.com",
                Contactpersoon = "Carol Johnson",
                BTWnummer = "NL123456789B03",
                Notities = "Project Manager",
                Debiteurnummer = 1003,
                FactuurNaam = "Bob Invoice",
                FactuurAdres = "Invoice Street 3",
                FactuurWoonplaats = "Utrecht",
                FactuurPostcode = "3000BC",
                FactuurContactpersoon = "Carol Johnson",
                NotitiesContactpersoon = "Excellent contact",
                GevondenIn = "Referral",
                FactuurEmail = "invoice.bob@example.com",
                Geblokkeerd = "No",
            },
            new KlantModel
            {
                KlantId = 4,
                Naam = "Charlie Brown",
                Adres = "Fourth Street 4",
                Woonplaats = "The Hague",
                Postcode = "4000AD",
                Telefoon = "0112233448",
                Fax = "0112233448",
                EmailAdres = "charliebrown@example.com",
                Contactpersoon = "David Brown",
                BTWnummer = "NL123456789B04",
                Notities = "HR Manager",
                Debiteurnummer = 1004,
                FactuurNaam = "Charlie Invoice",
                FactuurAdres = "Invoice Street 4",
                FactuurWoonplaats = "The Hague",
                FactuurPostcode = "4000BD",
                FactuurContactpersoon = "David Brown",
                NotitiesContactpersoon = "Very helpful contact",
                GevondenIn = "Advertisement",
                FactuurEmail = "invoice.charlie@example.com",
                Geblokkeerd = "No",
            },
        };
    }

    public KlantDTO? GetClientById(int clientId)
    {
        var model = clients.FirstOrDefault(c => c.Debiteurnummer == clientId);

        return model == null
            ? null
            : new KlantDTO
            {
                KlantId = model.KlantId,
                Naam = model.Naam,
                Adres = model.Adres,
                Woonplaats = model.Woonplaats,
                Postcode = model.Postcode,
                Telefoon = model.Telefoon,
                Fax = model.Fax,
                EmailAdres = model.EmailAdres,
                Contactpersoon = model.Contactpersoon,
                BTWnummer = model.BTWnummer,
                Notities = model.Notities,
                Debiteurnummer = model.Debiteurnummer,
                FactuurNaam = model.FactuurNaam,
                FactuurAdres = model.FactuurAdres,
                FactuurWoonplaats = model.FactuurWoonplaats,
                FactuurPostcode = model.FactuurPostcode,
                FactuurContactpersoon = model.FactuurContactpersoon,
                NotitiesContactpersoon = model.NotitiesContactpersoon,
                GevondenIn = model.GevondenIn,
                FactuurEmail = model.FactuurEmail,
                Geblokkeerd = model.Geblokkeerd,
            };
    }
}
