using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

public class KlantenService : IKlantenService
{
    private readonly IKlantenRepo _clientRepository;

    public KlantenService(IKlantenRepo clientRepository)
    {
        this._clientRepository = clientRepository;
    }

    public async Task CreateClientAsync(KlantModel client)
    {
        if (!ValidateFields(client))
        {
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");
        }
        try
        {
            await _clientRepository.AddClientAsync(client);
        }
        catch { }
    }

    public async Task DeleteClientAsync(int clientId)
    {
        try
        {
            await _clientRepository.DeleteClientAsync(clientId);
        }
        catch { }
    }

    public async Task<KlantDTO> GetClientAsync(int clientId)
    {
        if (clientId < 1)
        {
            throw new InvalidOperationException("ID cannot be negative");
        }
        var client = await _clientRepository.GetClientAsync(clientId);
        if (client == null)
        {
            Console.WriteLine("IMSUHBDCIBHVU");
            throw new ArgumentException($"Client with ID {clientId} not found.");
        }

        return new KlantDTO
        {
            KlantId = client.KlantId,
            Naam = client.Naam,
            Adres = client.Adres,
            Woonplaats = client.Woonplaats,
            Postcode = client.Postcode,
            Telefoon = client.Telefoon,
            Fax = client.Fax,
            EmailAdres = client.EmailAdres,
            Contactpersoon = client.Contactpersoon,
            BTWnummer = client.BTWnummer,
            Notities = client.Notities,
            Debiteurnummer = client.Debiteurnummer,
            FactuurNaam = client.FactuurNaam,
            FactuurAdres = client.FactuurAdres,
            FactuurWoonplaats = client.FactuurWoonplaats,
            FactuurPostcode = client.FactuurPostcode,
            FactuurContactpersoon = client.FactuurContactpersoon,
            NotitiesContactpersoon = client.NotitiesContactpersoon,
            GevondenIn = client.GevondenIn,
            FactuurEmail = client.FactuurEmail,
            Geblokkeerd = client.Geblokkeerd,
        };
    }

    public async Task<KlantDTO> GetClientAsync(string clientName)
    {
        if (string.IsNullOrWhiteSpace(clientName))
        {
            throw new InvalidOperationException("Client name must not be empty.");
        }

        var client = await _clientRepository.GetClientAsync(clientName);
        if (client == null)
        {
            throw new ArgumentException($"Client with name '{clientName}' not found.");
        }

        return new KlantDTO
        {
            KlantId = client.KlantId,
            Naam = client.Naam,
            Adres = client.Adres,
            Woonplaats = client.Woonplaats,
            Postcode = client.Postcode,
            Telefoon = client.Telefoon,
            Fax = client.Fax,
            EmailAdres = client.EmailAdres,
            Contactpersoon = client.Contactpersoon,
            BTWnummer = client.BTWnummer,
            Notities = client.Notities,
            Debiteurnummer = client.Debiteurnummer,
            FactuurNaam = client.FactuurNaam,
            FactuurAdres = client.FactuurAdres,
            FactuurWoonplaats = client.FactuurWoonplaats,
            FactuurPostcode = client.FactuurPostcode,
            FactuurContactpersoon = client.FactuurContactpersoon,
            NotitiesContactpersoon = client.NotitiesContactpersoon,
            GevondenIn = client.GevondenIn,
            FactuurEmail = client.FactuurEmail,
            Geblokkeerd = client.Geblokkeerd,
        };
    }

    public async Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetFlagMastOffersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientAsync(clientId);

        if (client == null || client.PrijsopgaveVlaggenEnMasten == null)
        {
            return new List<PrijsopgaveVlaggenEnMastenDTO>();
        }

        return client
            .PrijsopgaveVlaggenEnMasten.Select(offer => new PrijsopgaveVlaggenEnMastenDTO(offer))
            .ToList();
    }

    public async Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetPrintedOffersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientAsync(clientId);

        if (client == null || client.PrijsopgaveBedrukteVlaggen == null)
        {
            return new List<PrijsopgaveBedrukteVlaggenDTO>();
        }

        return client
            .PrijsopgaveBedrukteVlaggen.Select(offer => new PrijsopgaveBedrukteVlaggenDTO(offer))
            .ToList();
    }

    public async Task<List<OrderVlaggenEnMastenDTO>> GetFlagMastOrdersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientAsync(clientId);

        if (client == null || client.OrderVlaggenEnMasten == null)
        {
            return new List<OrderVlaggenEnMastenDTO>();
        }

        return client
            .OrderVlaggenEnMasten.Select(order => new OrderVlaggenEnMastenDTO(order))
            .ToList();
    }

    public async Task<List<OrderBedrukteVlaggenDTO>> GetPrintedOrdersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientAsync(clientId);

        if (client == null || client.OrderBedrukteVlaggen == null)
        {
            return new List<OrderBedrukteVlaggenDTO>();
        }

        return client
            .OrderBedrukteVlaggen.Select(order => new OrderBedrukteVlaggenDTO(order))
            .ToList();
    }

    private bool ValidateFields(object client)
    {
        var properties = client.GetType().GetProperties();
        foreach (var prop in properties)
        {
            var maxLengthAttr =
                prop.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault()
                as MaxLengthAttribute;

            if (maxLengthAttr != null)
            {
                var value = prop.GetValue(client) as string;
                if (value != null && value.Length > maxLengthAttr.Length)
                {
                    Console.WriteLine(
                        $"Property {prop.Name} exceeds max length of {maxLengthAttr.Length}."
                    );
                    return false;
                }
            }
        }

        return true;
    }
}
