using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Repositories;

public interface IOrderBetalingRepo
{
    Task<OrderBedrukteVlaggenModel?> GetOrderAsync(int orderId);
    Task AddOrderAsync(OrderBedrukteVlaggenModel order);
    Task<List<OrderBedrukteVlaggenModel>> GetAllOrdersAsync();
    Task DeleteOrderAsync(int orderId);
    Task<bool> UpdateOrderAsync(OrderBedrukteVlaggenModel order);
}
