using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces;

public interface IHuurcontractRepo
{
    Task<HuurcontractModel?> GetContractAsync(int huurcontractId);
    Task<List<HuurcontractModel>> GetContractsByClientIdAsync(int klantId);
    Task<int?> AddContractAsync(HuurcontractModel huurcontract);
    Task UpdateContractAsync(HuurcontractModel huurcontract);
    Task DeleteContractAsync(int huurcontractId);
    Task<int> GetMaxContractIdAsync();
    /* Task<List<HuurcontractRegelsModel>> GetContractRegelsAsync(int contractId); */
}
