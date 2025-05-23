using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces;

public interface IKlantenRepo
{
    Task<KlantModel?> GetClientAsync(int clientId);
    Task<KlantModel?> GetClientAsync(string clientName);
    Task<int?> AddClientAsync(KlantModel client);
    Task<List<KlantModel>> GetAllClientsAsync();
    Task DeleteClientAsync(int clientId);
    Task UpdateClientAsync(KlantModel client);
    Task<KlantModel?> GetClientWithInvoicesAsync(int clientID);
    Task<KlantModel?> GetClientWithRemindersAsync(int clientID);
    Task<KlantModel?> GetClientWithContractsAsync(int clientID);
    Task<KlantModel?> GetClientWithPrintedOrdersAsync(int clientID);
    Task<KlantModel?> GetClientWithPrintedOffersAsync(int clientID);
    Task<KlantModel?> GetClientWithFlagOffersAsync(int clientID);
    Task<KlantModel?> GetClientWithFlagOrdersAsync(int clientID);
}
