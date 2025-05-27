using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderVlaggenMastService
    {
        public Task<IEnumerable<OrderVlaggenEnMastenDTO>> GetAllClientOrders(int ClientId);
    }
}
