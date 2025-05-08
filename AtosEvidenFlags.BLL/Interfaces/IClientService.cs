using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

public interface IClientService
{
    Task CreateClientAsync(KlantModel client);
    Task DeleteClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(int clientId);
    Task GetClientFlagMastOffersAsync(int clientId);
    Task GetClientPrintedFlagOffersAsync(int clientId);
    Task GetClientFlagMastOrdersAsync(int clientId);
    Task GetClientPrintedFlagOrdersAsync(int clientId);
    Task GetRentContractAsync(int clientId);
    Task GetClientInvoicesAsync(int clientId);
}
