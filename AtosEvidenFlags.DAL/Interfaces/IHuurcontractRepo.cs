using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IHuurcontractRepo
    {
        Task<HuurcontractModel?> GetContractAsync(int contractId);
        Task<List<HuurcontractRegelsModel>> GetContractRegelsAsync(int contractId);

    }
}
