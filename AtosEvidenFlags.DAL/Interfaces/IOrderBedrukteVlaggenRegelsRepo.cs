using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IOrderBedrukteVlaggenRegelsRepo
    {
        public Task<List<OrderBedrukteVlaggenRegelsModel>> GetAllOrderRows(int orderId);
        public Task<List<OrderBedrukteVlaggenRegelsModel>> GetAllRows();
        public Task UpdateRowAsync(OrderBedrukteVlaggenRegelsModel row);
        public Task AddRowAsync(OrderBedrukteVlaggenRegelsModel row);
    }
}
