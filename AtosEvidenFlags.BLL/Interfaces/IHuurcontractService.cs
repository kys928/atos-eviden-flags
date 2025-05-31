using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces;

public interface IHuurcontractService
{
    Task<int?> CreateContractAsync(HuurcontractDTO contract);
    Task<HuurcontractDTO> GetContractAsync(int contractId);
    Task<List<HuurcontractDTO>> GetContractsByClientIdAsync(int clientId);
    Task UpdateContractAsync(HuurcontractDTO contract);
    Task DeleteContractAsync(int contractId);
    Task<int> GetMaxContractIdAsync();
    /* Task<List<HuurcontractRegelsDTO>> GetContractRegelsAsync(int contractId); */
}
