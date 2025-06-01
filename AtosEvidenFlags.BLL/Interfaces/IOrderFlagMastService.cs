using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderFlagMastService
    {
        public Task<IEnumerable<OrderVlaggenEnMastenModel>> GetClientFlagMastOrders(int ClientId);
        public Task CreateFlagMastOrder(OrderVlaggenEnMastenModel newOrder);
        public Task DeleteFlagMastOrder(OrderVlaggenEnMastenModel targetOrder);
    }
}
