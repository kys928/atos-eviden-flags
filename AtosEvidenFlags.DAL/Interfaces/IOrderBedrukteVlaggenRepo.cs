using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces;

public interface IOrderBedrukteVlaggenRepo
{
    Task<OrderBedrukteVlaggenModel?> GetOrderAsync(int orderId);
    Task AddOrderAsync(OrderBedrukteVlaggenModel order);
    Task<List<OrderBedrukteVlaggenModel>> GetAllOrdersAsync();
    Task DeleteOrderAsync(int orderId);
    Task<bool> UpdateOrderAsync(OrderBedrukteVlaggenModel order);
    Task<OrderBedrukteVlaggenModel?> GetOrderBedrukteVlaggenByIdAsync(int orderId);
    Task<IEnumerable<OrderBedrukteVlaggenRegelsModel>> GetOrderBedrukteVlaggenRowsAsync(int orderId);
}
