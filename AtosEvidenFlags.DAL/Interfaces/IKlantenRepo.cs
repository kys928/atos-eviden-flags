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
}
