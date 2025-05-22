using AtosEvidenFlags.BLL.DTO;

public interface IKlantenService
{
    Task<int?> CreateClientAsync(KlantDTO client);
    Task DeleteClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(string clientName);

    Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetFlagMastOffersAsync(int clientId);
    Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetPrintedOffersAsync(int clientId);
    Task<List<OrderVlaggenEnMastenDTO>> GetFlagMastOrdersAsync(int clientId);
    Task<List<OrderBedrukteVlaggenDTO>> GetPrintedOrdersAsync(int clientId);
    Task UpdateClientAsync(KlantDTO client);
}
