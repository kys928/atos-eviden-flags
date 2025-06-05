using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class OrderBedrukteVlaggenRegelsRepo : IOrderBedrukteVlaggenRegelsRepo
    {
        private readonly ApplicationDbContext _context;

        public OrderBedrukteVlaggenRegelsRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderBedrukteVlaggenRegelsModel>> GetAllOrderRows(int orderId)
        {
            foreach (OrderBedrukteVlaggenRegelsModel x in _context.OrderBedrukteVlaggenRegels)
            {
                if (x.OrderId == orderId)
                {
                    Console.WriteLine("Triggered");
                }
            }
            return await _context
                .OrderBedrukteVlaggenRegels.Where(x => x.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<OrderBedrukteVlaggenRegelsModel>> GetAllRows()
        {
            return await _context.OrderBedrukteVlaggenRegels.ToListAsync();
        }

        public async Task UpdateRowAsync(OrderBedrukteVlaggenRegelsModel row)
        {
            _context.OrderBedrukteVlaggenRegels.Update(row);
            await _context.SaveChangesAsync();
        }

        public async Task AddRowAsync(OrderBedrukteVlaggenRegelsModel row)
        {
            _context.OrderBedrukteVlaggenRegels.Add(row);
            await _context.SaveChangesAsync();
        }
    }
}
