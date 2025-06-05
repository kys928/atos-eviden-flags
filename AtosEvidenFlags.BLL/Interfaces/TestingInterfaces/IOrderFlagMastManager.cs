using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces
{
    public interface IOrderFlagMastManager
    {
        public Task<IEnumerable<OrderVlaggenEnMastenModel>> GetAllFlagMastOrders();
        public Task<IEnumerable<OrderVlaggenEnMastenModel>> GetClientFlagMastOrders(int ClientId);
    }
}
