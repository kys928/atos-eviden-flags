using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.Interfaces;
using MailKit.Search;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderBedrukteVlaggenRegelsService : IOrderBedrukteVlaggenRegelsService
    {
        private readonly IOrderBedrukteVlaggenRegelsRepo _regelsRepo;
        public OrderBedrukteVlaggenRegelsService(IOrderBedrukteVlaggenRegelsRepo regelsRepo) {
            _regelsRepo = regelsRepo;
        }

        public async Task<List<OrderBedrukteVlaggenRegelsDTO>> GetAllOrderRows(int orderId) {
            List<OrderBedrukteVlaggenRegelsDTO> res = new();
            foreach (OrderBedrukteVlaggenRegelsModel x in await _regelsRepo.GetAllOrderRows(orderId)) {
                res.Add(new OrderBedrukteVlaggenRegelsDTO(x));
            }
            return res;
        }

        public async Task<List<OrderBedrukteVlaggenRegelsDTO>> GetAllRows() {
            List<OrderBedrukteVlaggenRegelsDTO> res = new();
            foreach (OrderBedrukteVlaggenRegelsModel x in await _regelsRepo.GetAllRows())
            {
                res.Add(new OrderBedrukteVlaggenRegelsDTO(x));
            }
            return res;
        }

        public async Task UpdateRowAsync(OrderBedrukteVlaggenRegelsModel row) {
            await _regelsRepo.UpdateRowAsync(row);
        }

        public async Task AddRowAsync(OrderBedrukteVlaggenRegelsModel row) {
            await _regelsRepo.AddRowAsync(row);
        }
    }
}
