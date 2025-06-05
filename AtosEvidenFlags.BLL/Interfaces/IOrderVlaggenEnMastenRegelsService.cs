using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderVlaggenEnMastenRegelsService
    {
        public Task<List<OrderVlaggenEnMastenRegelsDTO>> GetAllRows();
    }
}
