using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IHuurcontractRegelsRepo
    {
        public Task<List<HuurcontractRegelsModel>> GetAllRows();
    }
}
