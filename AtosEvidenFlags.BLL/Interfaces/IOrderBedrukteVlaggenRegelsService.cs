using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderBedrukteVlaggenRegelsService
    {
        public Task<List<OrderBedrukteVlaggenRegelsDTO>> GetAllOrderRows(int orderId);
        public Task<List<OrderBedrukteVlaggenRegelsDTO>> GetAllRows();

        public Task UpdateRowAsync(OrderBedrukteVlaggenRegelsModel row);

        public Task AddRowAsync(OrderBedrukteVlaggenRegelsModel row);
    }
}
