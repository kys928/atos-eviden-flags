using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

public class KlantenService : IKlantenService
{
    private readonly IKlantenRepo _clientRepository;

    public KlantenService(IKlantenRepo clientRepository)
    {
        this._clientRepository = clientRepository;
    }

    public async Task<List<KlantDTO>> GetAllClients() {
        List<KlantModel> list = await _clientRepository.GetAllClientsAsync();
        List<KlantDTO> result = new();
        foreach(KlantModel x in list){
            result.Add(new KlantDTO(x));
        }
        return result;
    }

    public async Task<int?> CreateClientAsync(KlantDTO client)
    {
        if (!ValidateFields(client))
        {
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");
        }

        KlantModel newClient = new KlantModel
        {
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

        int? clientId = await _clientRepository.AddClientAsync(newClient) ?? null;

        return clientId;
    }

    public async Task DeleteClientAsync(int clientId)
    {
        await _clientRepository.DeleteClientAsync(clientId);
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

        return new KlantDTO(client);
    }

    public async Task<List<FactuurDTO>> GetInvoicesAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientWithInvoicesAsync(clientId);

        if (client == null || client.Factuur == null)
        {
            return new List<FactuurDTO>();
        }

        return client.Factuur.Select(invoice => new FactuurDTO(invoice)).ToList();
    }

    public async Task<List<HerinneringDTO>> GetRemindersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientWithRemindersAsync(clientId);

        if (client == null || client.Herinnering == null)
        {
            return new List<HerinneringDTO>();
        }

        return client.Herinnering.Select(reminder => new HerinneringDTO(reminder)).ToList();
    }

    public async Task<List<HuurcontractDTO>> GetContractsAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientWithContractsAsync(clientId);

        if (client == null || client.Huurcontract == null)
        {
            return new List<HuurcontractDTO>();
        }

        return client.Huurcontract.Select(contract => new HuurcontractDTO(contract)).ToList();
    }

    public async Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetFlagOffersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientWithFlagOffersAsync(clientId);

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
        KlantModel client = await _clientRepository.GetClientWithPrintedOffersAsync(clientId);

        if (client == null || client.PrijsopgaveBedrukteVlaggen == null)
        {
            return new List<PrijsopgaveBedrukteVlaggenDTO>();
        }

        return client
            .PrijsopgaveBedrukteVlaggen.Select(offer => new PrijsopgaveBedrukteVlaggenDTO(offer))
            .ToList();
    }

    public async Task<List<OrderVlaggenEnMastenDTO>> GetFlagOrdersAsync(int clientId)
    {
        KlantModel client = await _clientRepository.GetClientWithFlagOrdersAsync(clientId);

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
        KlantModel client = await _clientRepository.GetClientWithPrintedOrdersAsync(clientId);

        if (client == null || client.OrderBedrukteVlaggen == null)
        {
            return new List<OrderBedrukteVlaggenDTO>();
        }

        return client
            .OrderBedrukteVlaggen.Select(order => new OrderBedrukteVlaggenDTO(order))
            .ToList();
    }

    public async Task UpdateClientAsync(KlantDTO client)
    {
        if (!ValidateFields(client))
        {
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");
        }

        var existingClient = await _clientRepository.GetClientAsync(client.KlantId.Value);

        if (existingClient == null)
        {
            throw new ArgumentException($"Client with ID {client.KlantId} not found.");
        }

        // Update properties
        existingClient.Naam = client.Naam;
        existingClient.Adres = client.Adres;
        existingClient.Woonplaats = client.Woonplaats;
        existingClient.Postcode = client.Postcode;
        existingClient.Telefoon = client.Telefoon;
        existingClient.Fax = client.Fax;
        existingClient.EmailAdres = client.EmailAdres;
        existingClient.Contactpersoon = client.Contactpersoon;
        existingClient.BTWnummer = client.BTWnummer;
        existingClient.Notities = client.Notities;
        existingClient.Debiteurnummer = client.Debiteurnummer;
        existingClient.FactuurNaam = client.FactuurNaam;
        existingClient.FactuurAdres = client.FactuurAdres;
        existingClient.FactuurWoonplaats = client.FactuurWoonplaats;
        existingClient.FactuurPostcode = client.FactuurPostcode;
        existingClient.FactuurContactpersoon = client.FactuurContactpersoon;
        existingClient.NotitiesContactpersoon = client.NotitiesContactpersoon;
        existingClient.GevondenIn = client.GevondenIn;
        existingClient.FactuurEmail = client.FactuurEmail;
        existingClient.Geblokkeerd = client.Geblokkeerd;

        await _clientRepository.UpdateClientAsync(existingClient);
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
