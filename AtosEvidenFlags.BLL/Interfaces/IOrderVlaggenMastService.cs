using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IOrderVlaggenMastService
    {
        public Task<IEnumerable<OrderVlaggenEnMastenDTO>> GetAllClientOrders(int ClientId);
    }
}
