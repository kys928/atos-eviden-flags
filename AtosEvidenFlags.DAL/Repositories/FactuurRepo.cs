using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using AtosEvidenFlags.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class FactuurRepo : IFactuurRepo
    {
        private readonly ApplicationDbContext _context;

        public FactuurRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<FactuurModel>> GetAllInvoices() {
            return await _context.Factuur.ToListAsync();
        }

        public async Task<List<FactuurModel>> GetAllClientInvoices(int clientId)
        {
            return await _context.Factuur
                .Where(x => x.KlantId == clientId)
                .ToListAsync();
        }

        public async Task<FactuurModel> GetFactuurFromId(int factuurId) {
            return await _context.Factuur.FirstOrDefaultAsync(x => x.FactuurId == factuurId);
        }
    }
}
