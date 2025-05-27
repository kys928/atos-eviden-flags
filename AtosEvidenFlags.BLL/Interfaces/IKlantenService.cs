using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

public interface IKlantenService
{
    Task CreateClientAsync(KlantModel client);
    Task DeleteClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(string clientName);

    Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetFlagMastOffersAsync(int clientId);
    Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetPrintedOffersAsync(int clientId);
    Task<List<OrderVlaggenEnMastenDTO>> GetFlagMastOrdersAsync(int clientId);
    Task<List<OrderBedrukteVlaggenDTO>> GetPrintedOrdersAsync(int clientId);

    public Task<List<KlantDTO>> GetAllClients();
}
