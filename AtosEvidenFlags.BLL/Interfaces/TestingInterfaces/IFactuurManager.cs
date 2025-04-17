using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces
{
    public interface IFactuurManager
    {
        FactuurModel GetFactuurById(int factuurId);
        void AddFactuur(FactuurModel factuur);
    }
}
