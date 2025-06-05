using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IFactuurRegelsRepo
    {
        public Task<List<FactuurRegelsModel>> GetAllRows();
        public Task CreateNewRow(FactuurRegelsModel row);
    }
}
