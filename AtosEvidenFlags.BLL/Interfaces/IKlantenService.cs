using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

public interface IKlantenService
{
    Task CreateClientAsync(KlantModel client);
    Task DeleteClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(int clientId);
    Task<KlantDTO> GetClientAsync(string clientName);
    Task<List<PrijsopgaveVlaggenEnMastenDTO>> GetClientFlagMastOffersAsync(int clientId);
}
