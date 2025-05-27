using AtosEvidenFlags.BLL.DTO;

public interface IHuurcontractService
{
    Task<int?> CreateContractAsync(HuurcontractDTO contract);
    Task<HuurcontractDTO> GetContractAsync(int contractId);
    Task<List<HuurcontractDTO>> GetContractsByClientIdAsync(int clientId);
    Task UpdateContractAsync(HuurcontractDTO contract);
    Task DeleteContractAsync(int contractId);
    Task<int> GetMaxContractIdAsync();
}
