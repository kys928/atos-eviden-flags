using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IOrderBedrukteVlaggenRegelsRepo
    {
        public Task<List<OrderBedrukteVlaggenRegelsModel>> GetAllOrderRows(int orderId);
        public Task<List<OrderBedrukteVlaggenRegelsModel>> GetAllRows();
    }
}
