using AtosEvidenFlags.BLL.DTO;

public interface IKlantenService
{
    Task<int?> CreateClientAsync(KlantDTO client);
    Task DeleteClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(string clientName);

    Task<List<FactuurDTO>> GetInvoicesAsync(int clientId);
    Task<List<HerinneringDTO>> GetRemindersAsync(int clientId);
    Task<List<HuurcontractDTO>> GetContractsAsync(int clientId);
    Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetFlagOffersAsync(int clientId);
    Task<List<PrijsopgaveBedrukteVlaggenDTO>> GetPrintedOffersAsync(int clientId);
    Task<List<OrderVlaggenEnMastenDTO>> GetFlagOrdersAsync(int clientId);
    Task<List<OrderBedrukteVlaggenDTO>> GetPrintedOrdersAsync(int clientId);

    public Task<List<KlantDTO>> GetAllClients();
    Task UpdateClientAsync(KlantDTO client);
}
