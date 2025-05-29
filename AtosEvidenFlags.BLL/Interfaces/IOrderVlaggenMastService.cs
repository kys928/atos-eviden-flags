using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderVlaggenMastService
    {
		Task<List<OrderVlaggenEnMastenDTO>> GetAllClientOrders(int ClientId);
		Task<OrderVlaggenEnMastenDTO> CreateFlagMastOrderAsync(OrderVlaggenEnMastenDTO dto);
		Task<OrderVlaggenEnMastenDTO> GetOrderById(int orderId);
		Task<List<OrderVlaggenEnMastenRegelsDTO>> GetOrderBedrukteVlaggenRows(int orderId);
		Task<bool> UpdateFlagMastOrderAsync(OrderVlaggenEnMastenDTO dto);
		Task<int> GetMaxOrderIdAsync();
		Task<bool> OrderExistsAsync(int orderId);


	}
}
