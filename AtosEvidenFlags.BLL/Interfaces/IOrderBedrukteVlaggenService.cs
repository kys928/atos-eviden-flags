using AtosEvidenFlags.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderBedrukteVlaggenService
    {
        public Task<List<OrderBedrukteVlaggenDTO>> GetAllPrintedOrders();
        Task<OrderBedrukteVlaggenDTO> GetPrintedFlagOrderById(int orderId);

        Task<List<OrderBedrukteVlaggenRegelsDTO>> GetOrderBedrukteVlaggenRows(int orderId);

    }
}
