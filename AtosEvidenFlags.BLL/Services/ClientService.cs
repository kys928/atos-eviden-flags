using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;

public class ClientService : IClientService
{
    /* private readonly IClientRepository _clientRepository; */
    private readonly IClientManager _clientManager;

    public ClientService(IClientManager clientManager)
    {
        this._clientManager = clientManager;
    }

    /* public ClientService(IClientRepository clientRepository) */
    /* { */
    /*     this._clientRepository = clientRepository; */
    /* } */

    public async Task CreateClientAsync(
        string name,
        string address,
        string residence,
        string postcode,
        string phoneNumber,
        string fax,
        string email,
        string contactPerson,
        string BTWNumber,
        string notes,
        int debitNumber,
        string nameOnInvoice,
        string invoiceAddress,
        string invoiceResidence,
        string invoicePostcode,
        string invoiceContactPerson,
        string notesContactPerson,
        string foundIn,
        string invoiceEmail,
        string blocked
    )
    {
        KlantModel client = new KlantModel
        {
            Naam = name,
            Adres = address,
            Woonplaats = residence,
            Postcode = postcode,
            Telefoon = phoneNumber,
            Fax = fax,
            EmailAdres = email,
            Contactpersoon = contactPerson,
            BTWnummer = BTWNumber,
            Notities = notes,
            Debiteurnummer = debitNumber,
            FactuurNaam = nameOnInvoice,
            FactuurAdres = invoiceAddress,
            FactuurWoonplaats = invoiceResidence,
            FactuurPostcode = invoicePostcode,
            FactuurContactpersoon = invoiceContactPerson,
            NotitiesContactpersoon = notesContactPerson,
            GevondenIn = foundIn,
            FactuurEmail = invoiceEmail,
            Geblokkeerd = blocked,
        };

        if (!ValidateFields(client))
        {
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");
        }
        /* try */
        /*         { */
        /*             /1* _clientRepository.AddClientAsync(client); *1/ */
        /*         } */
        /*         catch { } */
        // For Unit Testing
    }

    public async Task DeleteClientAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.DeleteClientAsync(clientId); */
        }
        catch { }
    }

    public async Task<KlantDTO> GetClientInfoAsync(int clientId)
    {
        return await Task.Run(() =>
        {
            if (clientId < 1)
            {
                throw new InvalidOperationException("ID cannot be negative");
            }
            // For the Unit Test I'm calling the manager (the mock repository)
            var client = _clientManager.GetClientById(clientId);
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
        });
        /* try */
        /*     { */
        /*         /1* await _clientRepository.GetClientInfoAsync(clientId); *1/ */
        /*     } */
        /*     catch { } */
    }

    public async Task GetClientFlagMastOffersAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.GetClientFlagMastOffersAsync(clientId); */
        }
        catch { }
    }

    public async Task GetClientPrintedFlagOffersAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.GetClientPrintedFlagOffersAsync(clientId); */
        }
        catch { }
    }

    public async Task GetClientFlagMastOrdersAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.GetClientFlagMastOrdersAsync(clientId); */
        }
        catch { }
    }

    public async Task GetClientPrintedFlagOrdersAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.GetClientPrintedFlagOrdersAsync(clientId); */
        }
        catch { }
    }

    public async Task GetRentContractAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.GetRentContract(clientId); */
        }
        catch { }
    }

    public async Task GetClientInvoicesAsync(int clientId)
    {
        throw new NotImplementedException("You need to take out placesholders for unit testing");
        try
        {
            /* await _clientRepository.GetClientInvoicesAsync(clientId); */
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
