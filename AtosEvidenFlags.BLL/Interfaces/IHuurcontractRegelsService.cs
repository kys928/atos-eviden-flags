using AtosEvidenFlags.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IHuurcontractRegelsService
    {
        public Task<List<HuurcontractRegelsDTO>> GetAllRows();
    }
}
