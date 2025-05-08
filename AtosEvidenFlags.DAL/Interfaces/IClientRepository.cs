using AtosEvidenFlags.DAL.Models;

public interface IClientRepository
{
    Task AddClientAsync(KlantModel client);
    Task DeleteClientAsync(int clientId);
    Task<KlantModel?> GetClientAsync(int clientId);
    Task GetClientFlagMastOffersAsync(int clientId);
    Task GetClientPrintedFlagOffersAsync(int clientId);
    Task GetClientFlagMastOrdersAsync(int clientId);
    Task GetClientPrintedFlagOrdersAsync(int clientId);
    Task GetRentContract(int clientId);
    Task GetClientInvoicesAsync(int clientId);
}
