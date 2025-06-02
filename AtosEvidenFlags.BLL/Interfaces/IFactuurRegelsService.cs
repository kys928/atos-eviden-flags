using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IFactuurRegelsService
    {
        public Task<List<FactuurRegelsDTO>> GetAllRows();
        public Task CreateNewRow(FactuurRegelsModel row);
    }
}
