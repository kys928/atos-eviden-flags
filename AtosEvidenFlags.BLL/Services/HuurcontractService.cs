using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;

namespace AtosEvidenFlags.BLL.Services
{
    public class HuurcontractService: IHuurcontractService
    {
        private readonly IHuurcontractRepo _repo;

        public HuurcontractService(IHuurcontractRepo repo)
        {
            _repo = repo;
        }

        public async Task<HuurcontractDTO> GetContractById(int contractId)
        {
            var model = await _repo.GetContractAsync(contractId)
                        ?? throw new KeyNotFoundException($"Huurcontract {contractId} not found.");
            return new HuurcontractDTO(model);
        }

        public async Task<List<HuurcontractRegelsDTO>> GetContractRegelsAsync(int contractId)
        {
            var rows = await _repo.GetContractRegelsAsync(contractId);
            return rows
                .Select(r => new HuurcontractRegelsDTO(r))
                .ToList();
        }
    }
}
