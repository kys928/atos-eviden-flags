using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Repositories;

public interface IOrderBedrukteVlaggenRepo
{
    Task<OrderBedrukteVlaggenModel?> GetOrderAsync(int orderId);
    Task AddClientAsync(OrderBedrukteVlaggenModel order);
    Task<List<OrderBedrukteVlaggenModel>> GetAllOrdersAsync();
    Task DeleteOrderAsync(int orderId);
    Task<bool> UpdateOrderAsync(OrderBedrukteVlaggenModel order);
}
