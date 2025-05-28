using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface ILeverancierRepo
    {
        public Task<LeverancierModel?> GetSpecificLeverancier(int leverancierId);

        public Task<List<LeverancierModel>> GetAllLeveranciers();
    }
}
