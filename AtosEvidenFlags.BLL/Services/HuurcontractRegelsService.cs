using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Services
{
    public class HuurcontractRegelsService : IHuurcontractRegelsService
    {
        private readonly IHuurcontractRegelsRepo _repo;
        public HuurcontractRegelsService(IHuurcontractRegelsRepo repo) {
            _repo = repo;
        }

        public async Task<List<HuurcontractRegelsDTO>> GetAllRows() {
            return (await _repo.GetAllRows()).Select(x => new HuurcontractRegelsDTO(x)).ToList();
        }
    }
}
