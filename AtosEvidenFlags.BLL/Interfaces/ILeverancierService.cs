using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface ILeverancierService
    {
        public Task<LeverancierDTO> GetSpecificLeverancier(int leverancierId);

        public Task<List<LeverancierDTO>> GetAllLeveranciers();
    }
}
