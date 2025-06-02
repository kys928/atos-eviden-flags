using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IFactuurRegelsRepo
    {
        public Task<List<FactuurRegelsModel>> GetAllRows();
        public Task CreateNewRow(FactuurRegelsModel row);
    }
}
