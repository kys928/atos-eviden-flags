using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class HuurcontractRepo : IHuurcontractRepo
    {
        private readonly ApplicationDbContext _ctx;
        public HuurcontractRepo(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<HuurcontractModel?> GetContractAsync(int contractId) =>
            await _ctx.Huurcontract
                      .FirstOrDefaultAsync(c => c.HuurcontractId == contractId);

        public async Task<List<HuurcontractRegelsModel>> GetContractRegelsAsync(int contractId) =>
            await _ctx.HuurcontractRegels
                      .Where(r => r.HuurcontractId == contractId)
                      .OrderBy(r => r.Sorteervolgorde)
                      .ToListAsync();
    }
}
