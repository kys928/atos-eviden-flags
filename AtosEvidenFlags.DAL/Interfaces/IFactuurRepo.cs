using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IFactuurRepo
    {
        Task<FactuurModel?> GetFactuurByIdAsync(int factuurId);
        Task<List<FactuurModel>> GetAllFacturenAsync();
        Task<List<FactuurModel>> GetFacturenByKlantIdAsync(int klantId);
        Task AddFactuurAsync(FactuurModel factuur);
        Task UpdateFactuurAsync(FactuurModel factuur);
        Task DeleteFactuurAsync(int factuurId);
        Task<List<FactuurModel>> SearchFacturenAsync(string searchTerm);
        Task<List<FactuurRegelsModel>> GetFactuurRegelsAsync(int factuurId);
    }
}
