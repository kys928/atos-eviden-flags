using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
public interface IHuurcontractService
{
    Task<int?> CreateContractAsync(HuurcontractDTO contract);
    Task<HuurcontractDTO> GetContractAsync(int contractId);
    Task<List<HuurcontractDTO>> GetContractsByClientIdAsync(int clientId);
    Task UpdateContractAsync(HuurcontractDTO contract);
    Task DeleteContractAsync(int contractId);
    Task<int> GetMaxContractIdAsync();
        Task<HuurcontractDTO> GetContractById(int contractId);
        Task<List<HuurcontractRegelsDTO>> GetContractRegelsAsync(int contractId);
    }
}
