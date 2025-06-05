using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IFactuurRegelsService
    {
        public Task<List<FactuurRegelsDTO>> GetAllRows();
        public Task CreateNewRow(FactuurRegelsModel row);
    }
}
