using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IHuurcontractRegelsService
    {
        public Task<List<HuurcontractRegelsDTO>> GetAllRows();
    }
}
