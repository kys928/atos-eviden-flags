using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class OrderVlaggenEnMastenRegelsRepo : IOrderVlaggenEnMastenRegelsRepo
    {
        private readonly ApplicationDbContext _context;

        public OrderVlaggenEnMastenRegelsRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderVlaggenEnMastenRegelsModel>> GetAllRows()
        {
            return await _context.OrderVlaggenEnMastenRegels.ToListAsync();
        }
    }
}
