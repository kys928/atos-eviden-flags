using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class LeverancierRepo : ILeverancierRepo
    {
        private readonly ApplicationDbContext _context;

        public LeverancierRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LeverancierModel?> GetSpecificLeverancier(int leverancierId) {
            return await _context.Leverancier.FirstOrDefaultAsync(x => x.LeverancierId == leverancierId);
        }

        public async Task<List<LeverancierModel>> GetAllLeveranciers() {
            return await _context.Leverancier.ToListAsync();
        }
    }
}
