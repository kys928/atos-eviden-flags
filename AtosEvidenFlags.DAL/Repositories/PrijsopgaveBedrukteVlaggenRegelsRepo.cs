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
    public class PrijsopgaveBedrukteVlaggenRegelsRepo : IPrijsopgaveBedrukteVlaggenRegelsRepo
    {
        private readonly ApplicationDbContext _context;
        public PrijsopgaveBedrukteVlaggenRegelsRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetAllRows() {
            return await _context.PrijsopgaveBedrukteVlaggenRegels.ToListAsync();
        }
    }
}
