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
        Task<HuurcontractDTO> GetContractById(int contractId);
        Task<List<HuurcontractRegelsDTO>> GetContractRegelsAsync(int contractId);
    }
}
