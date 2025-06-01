using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderBedrukteVlaggenService : IOrderBedrukteVlaggenService
    {
        private readonly IOrderBedrukteVlaggenRepo _orderBedrukteVlaggenRepo;

        public OrderBedrukteVlaggenService(IOrderBedrukteVlaggenRepo orderBedrukte)
        {
            _orderBedrukteVlaggenRepo = orderBedrukte;
        }

        public async Task<List<OrderBedrukteVlaggenDTO>> GetAllPrintedOrders()
        {
            List<OrderBedrukteVlaggenDTO> result = new();
            foreach (
                OrderBedrukteVlaggenModel x in await _orderBedrukteVlaggenRepo.GetAllOrdersAsync()
            )
            {
                result.Add(new OrderBedrukteVlaggenDTO(x));
            }
            return result;
        }

        public async Task<OrderBedrukteVlaggenDTO> GetPrintedFlagOrderById(int orderId)
        {
            var model =
                await _orderBedrukteVlaggenRepo.GetOrderBedrukteVlaggenByIdAsync(orderId)
                ?? throw new KeyNotFoundException($"Printed‐flag order {orderId} not found.");
            return new OrderBedrukteVlaggenDTO(model);
        }

        // ← NEW: fetch all regels for that printed‐flag order
        public async Task<List<OrderBedrukteVlaggenRegelsDTO>> GetOrderBedrukteVlaggenRows(
            int orderId
        )
        {
            var rows = await _orderBedrukteVlaggenRepo.GetOrderBedrukteVlaggenRowsAsync(orderId);
            return rows.Select(r => new OrderBedrukteVlaggenRegelsDTO(r)).ToList();
        }

        public async Task AddOrderAsync(OrderBedrukteVlaggenModel model) {
            await _orderBedrukteVlaggenRepo.AddOrderAsync(model);
        }

        public async Task UpdateOrderAsync(OrderBedrukteVlaggenModel model) {
            await _orderBedrukteVlaggenRepo.UpdateOrderAsync(model);
        }
    }
}
