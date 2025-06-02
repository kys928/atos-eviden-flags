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
    public class FactuurRegelsRepo : IFactuurRegelsRepo
    {
        private readonly ApplicationDbContext _context;
        public FactuurRegelsRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<FactuurRegelsModel>> GetAllRows() {
            return await _context.FactuurRegels.ToListAsync();
        }

        public async Task CreateNewRow(FactuurRegelsModel row) {
            _context.FactuurRegels.Add(row);
            await _context.SaveChangesAsync();
        }
    }
}
