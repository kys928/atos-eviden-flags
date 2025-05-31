using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderBedrukteVlaggenService
    {
        public Task<List<OrderBedrukteVlaggenDTO>> GetAllPrintedOrders();
        Task<OrderBedrukteVlaggenDTO> GetPrintedFlagOrderById(int orderId);

        Task<List<OrderBedrukteVlaggenRegelsDTO>> GetOrderBedrukteVlaggenRows(int orderId);
    }
}
