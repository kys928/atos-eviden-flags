using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class FactuurRegelsService : IFactuurRegelsService
    {
        private readonly IFactuurRegelsRepo _repo;

        public FactuurRegelsService(IFactuurRegelsRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<FactuurRegelsDTO>> GetAllRows()
        {
            return (await _repo.GetAllRows()).Select(x => new FactuurRegelsDTO(x)).ToList();
        }

        public async Task CreateNewRow(FactuurRegelsModel row)
        {
            await _repo.CreateNewRow(row);
        }
    }
}
