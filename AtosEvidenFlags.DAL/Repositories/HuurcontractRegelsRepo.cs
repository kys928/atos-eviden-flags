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
    public class HuurcontractRegelsRepo : IHuurcontractRegelsRepo
    {
        private readonly ApplicationDbContext _context;

        public HuurcontractRegelsRepo(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<List<HuurcontractRegelsModel>> GetAllRows() {
            return await _context.HuurcontractRegels.ToListAsync();
        }
    }
}
