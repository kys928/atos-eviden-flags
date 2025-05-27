using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IFactuurRepo
    {
        public Task<List<FactuurModel>> GetAllInvoices();
        public Task<List<FactuurModel>> GetAllClientInvoices(int clientId);
        public Task<FactuurModel> GetFactuurFromId(int factuurId);
    }
}
