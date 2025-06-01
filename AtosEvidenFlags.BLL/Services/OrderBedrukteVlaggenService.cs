using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderBedrukteVlaggenService : IOrderBedrukteVlaggenService
    {
        readonly private IOrderBedrukteVlaggenRepo _orderBedrukteVlaggenRepo;

        public OrderBedrukteVlaggenService(IOrderBedrukteVlaggenRepo orderBedrukte){
            _orderBedrukteVlaggenRepo = orderBedrukte;
        }

        public async Task<List<OrderBedrukteVlaggenDTO>> GetAllPrintedOrders() {
            List<OrderBedrukteVlaggenDTO> result = new();
            foreach (OrderBedrukteVlaggenModel x in await _orderBedrukteVlaggenRepo.GetAllOrdersAsync()) {
                result.Add(new OrderBedrukteVlaggenDTO(x));
            }
            return result;
        }

        public async Task AddOrderAsync(OrderBedrukteVlaggenModel model) {
            await _orderBedrukteVlaggenRepo.AddOrderAsync(model);
        }

        public async Task UpdateOrderAsync(OrderBedrukteVlaggenModel model) {
            await _orderBedrukteVlaggenRepo.UpdateOrderAsync(model);
        }
    }
}
