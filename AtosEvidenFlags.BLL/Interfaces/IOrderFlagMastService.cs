using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderFlagMastService
    {
        public Task<IEnumerable<OrderVlaggenEnMastenModel>> GetClientFlagMastOrders(int ClientId);
        public Task CreateFlagMastOrder(OrderVlaggenEnMastenModel newOrder);
        public Task DeleteFlagMastOrder(OrderVlaggenEnMastenModel targetOrder);
    }
}
