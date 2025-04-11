using AtosEvidenFlags.BLL.DTO;

public interface IClientService
{
    Task CreateClientAsync(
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
    );
    Task DeleteClientAsync(int clientId);
    Task<KlantDTO> GetClientInfoAsync(int clientId);
    Task GetClientFlagMastOffersAsync(int clientId);
    Task GetClientPrintedFlagOffersAsync(int clientId);
    Task GetClientFlagMastOrdersAsync(int clientId);
    Task GetClientPrintedFlagOrdersAsync(int clientId);
    Task GetRentContractAsync(int clientId);
    Task GetClientInvoicesAsync(int clientId);
}
