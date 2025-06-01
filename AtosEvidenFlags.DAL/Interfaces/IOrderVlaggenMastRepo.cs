using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Repositories
{
    public interface IOrderVlaggenMastRepo
    {
        Task<OrderVlaggenEnMastenModel?> GetOrderAsync(int orderId);
        Task AddOrderAsync(OrderVlaggenEnMastenModel order);
        Task<List<OrderVlaggenEnMastenModel>> GetAllOrdersAsync();
        Task DeleteOrderAsync(int orderId);
        Task<bool> UpdateOrderAsync(OrderVlaggenEnMastenModel order);
        Task<IEnumerable<OrderVlaggenEnMastenModel>> GetAllClientOrders(int clientId);
        Task<IEnumerable<OrderVlaggenEnMastenRegelsModel>> GetOrderBedrukteVlaggenRowsAsync(
            int orderId
        );
        Task<int> GetMaxOrderIdAsync();
    }
}

