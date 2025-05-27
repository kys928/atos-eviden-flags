using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderVlaggenMastService
    {
        public Task<IEnumerable<OrderVlaggenEnMastenDTO>> GetAllClientOrders(int ClientId);
        Task<OrderVlaggenEnMastenDTO> GetOrderById(int orderId);
        Task<List<OrderVlaggenEnMastenRegelsDTO>> GetOrderBedrukteVlaggenRows(int orderId);
    }
}
