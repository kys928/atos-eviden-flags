using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderVlaggenMastService : IOrderVlaggenMastService
    {
        private readonly IOrderVlaggenMastRepo _ordervlaggenenmastenrepo;

        public OrderVlaggenMastService(IOrderVlaggenMastRepo x) {
            _ordervlaggenenmastenrepo = x;
        }

        public async Task<IEnumerable<OrderVlaggenEnMastenDTO>> GetAllClientOrders(int ClientId) {
            List<OrderVlaggenEnMastenDTO> returner = new();
            IEnumerable<OrderVlaggenEnMastenModel> hello = await _ordervlaggenenmastenrepo.GetAllClientOrders(ClientId);
            foreach (OrderVlaggenEnMastenModel x in hello) {
                OrderVlaggenEnMastenDTO newDTO = new OrderVlaggenEnMastenDTO(x);
                returner.Add(newDTO);
            }
            return returner;
        }
    }
}
