using AtosEvidenFlags.DAL.Models;

public class MockClientRepository : IClientRepository
{
    private readonly List<KlantModel> _clients = new List<KlantModel>
    {
        new KlantModel
        {
            KlantId = 1,
            Naam = "Alice Janssen",
            Adres = "Brouwersgracht 15",
            Woonplaats = "Amsterdam",
            Postcode = "1013LC",
            Telefoon = "0612345678",
            Fax = "0201234567",
            EmailAdres = "alice.janssen@example.com",
            Contactpersoon = "Bob de Vries",
            BTWnummer = "NL001234567B01",
            Notities = "Preferred customer",
            Debiteurnummer = 1001,
            FactuurNaam = "Alice Janssen B.V.",
            FactuurAdres = "Brouwersgracht 15",
            FactuurWoonplaats = "Amsterdam",
            FactuurPostcode = "1013LC",
            FactuurContactpersoon = "Bob de Vries",
            NotitiesContactpersoon = "Always responds quickly",
            GevondenIn = "LinkedIn",
            FactuurEmail = "finance@alicejanssenbv.nl",
            Geblokkeerd = "No",
        },
        new KlantModel
        {
            KlantId = 2,
            Naam = "Karel Pieters",
            Adres = "Lange Voorhout 34",
            Woonplaats = "Den Haag",
            Postcode = "2514EG",
            Telefoon = "0623456789",
            Fax = "0702345678",
            EmailAdres = "karel.pieters@example.com",
            Contactpersoon = "Emma Jansen",
            BTWnummer = "NL009876543B02",
            Notities = "Send invoices quarterly",
            Debiteurnummer = 1002,
            FactuurNaam = "Pieters Consultancy",
            FactuurAdres = "Lange Voorhout 34",
            FactuurWoonplaats = "Den Haag",
            FactuurPostcode = "2514EG",
            FactuurContactpersoon = "Emma Jansen",
            NotitiesContactpersoon = "Only reachable in mornings",
            GevondenIn = "Conference",
            FactuurEmail = "admin@pietersconsultancy.nl",
            Geblokkeerd = "No",
        },
        new KlantModel
        {
            KlantId = 3,
            Naam = "Maria van Dijk",
            Adres = "Nieuwezijds Voorburgwal 182",
            Woonplaats = "Amsterdam",
            Postcode = "1012SJ",
            Telefoon = "0634567890",
            Fax = "0203456789",
            EmailAdres = "maria.vandijk@example.com",
            Contactpersoon = "Tom Bakker",
            BTWnummer = "NL004321098B03",
            Notities = "Late payer, keep an eye",
            Debiteurnummer = 1003,
            FactuurNaam = "Van Dijk Design",
            FactuurAdres = "Nieuwezijds Voorburgwal 182",
            FactuurWoonplaats = "Amsterdam",
            FactuurPostcode = "1012SJ",
            FactuurContactpersoon = "Tom Bakker",
            NotitiesContactpersoon = "Hard to reach by phone",
            GevondenIn = "Google Search",
            FactuurEmail = "billing@vandijkdesign.nl",
            Geblokkeerd = "Yes",
        },
    };

    private int _nextId = 4;

    public Task AddClientAsync(KlantModel client)
    {
        client.KlantId = _nextId++;
        _clients.Add(client);
        return Task.CompletedTask;
    }

    public Task DeleteClientAsync(int clientId)
    {
        var client = _clients.FirstOrDefault(c => c.KlantId == clientId);
        if (client != null)
        {
            _clients.Remove(client);
        }
        return Task.CompletedTask;
    }

    public Task<KlantModel?> GetClientAsync(int clientId)
    {
        var client = _clients.FirstOrDefault(c => c.KlantId == clientId);
        return Task.FromResult(client);
    }

    public Task GetClientFlagMastOffersAsync(int clientId)
    {
        // Simulate retrieval logic
        return Task.CompletedTask;
    }

    public Task GetClientPrintedFlagOffersAsync(int clientId)
    {
        // Simulate retrieval logic
        return Task.CompletedTask;
    }

    public Task GetClientFlagMastOrdersAsync(int clientId)
    {
        // Simulate retrieval logic
        return Task.CompletedTask;
    }

    public Task GetClientPrintedFlagOrdersAsync(int clientId)
    {
        // Simulate retrieval logic
        return Task.CompletedTask;
    }

    public Task GetRentContract(int clientId)
    {
        // Simulate retrieval logic
        return Task.CompletedTask;
    }

    public Task GetClientInvoicesAsync(int clientId)
    {
        // Simulate retrieval logic
        return Task.CompletedTask;
    }

    public List<KlantModel> GetAllClients() => _clients;
}
