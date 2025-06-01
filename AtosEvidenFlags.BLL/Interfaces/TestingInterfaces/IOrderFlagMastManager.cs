using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces
{
    public interface IOrderFlagMastManager
    {
        public Task<IEnumerable<OrderVlaggenEnMastenModel>> GetAllFlagMastOrders();
        public Task<IEnumerable<OrderVlaggenEnMastenModel>> GetClientFlagMastOrders(int ClientId);
    }
}
