using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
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

    public async Task GetClientFlagMastOffersAsync(int clientId)
    {
        try
        {
            await _clientRepository.GetClientFlagMastOffersAsync(clientId);
        }
        catch { }
    }

    public async Task GetClientPrintedFlagOffersAsync(int clientId)
    {
        try
        {
            await _clientRepository.GetClientPrintedFlagOffersAsync(clientId);
        }
        catch { }
    }

    public async Task GetClientFlagMastOrdersAsync(int clientId)
    {
        try
        {
            await _clientRepository.GetClientFlagMastOrdersAsync(clientId);
        }
        catch { }
    }

    public async Task GetClientPrintedFlagOrdersAsync(int clientId)
    {
        try
        {
            await _clientRepository.GetClientPrintedFlagOrdersAsync(clientId);
        }
        catch { }
    }

    public async Task GetRentContractAsync(int clientId)
    {
        try
        {
            await _clientRepository.GetRentContract(clientId);
        }
        catch { }
    }

    public async Task GetClientInvoicesAsync(int clientId)
    {
        try
        {
            await _clientRepository.GetClientInvoicesAsync(clientId);
        }
        catch { }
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
