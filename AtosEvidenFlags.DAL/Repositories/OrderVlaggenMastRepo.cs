using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class OrderVlaggenMastRepo : IOrderVlaggenMastRepo
    {
        private readonly ApplicationDbContext _context;

        public OrderVlaggenMastRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrderVlaggenEnMastenModel?> GetOrderAsync(int orderId)
        {
            return await _context.OrderVlaggenEnMasten.FirstOrDefaultAsync(o =>
                o.OrderId == orderId
            );
        }

        public async Task AddOrderAsync(OrderVlaggenEnMastenModel order)
        {
            _context.OrderVlaggenEnMasten.Add(order);
            await _context.SaveChangesAsync();
            return;
        }

        public async Task<List<OrderVlaggenEnMastenModel>> GetAllOrdersAsync()
        {
            return await _context.OrderVlaggenEnMasten.ToListAsync();
        }

        public async Task DeleteOrderAsync(int orderId)
        {
            var order = await _context.OrderVlaggenEnMasten.FindAsync(orderId);
            if (order == null)
                return;

            _context.OrderVlaggenEnMasten.Remove(order);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateOrderAsync(OrderVlaggenEnMastenModel order)
        {
            _context.OrderVlaggenEnMasten.Update(order);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<OrderVlaggenEnMastenModel>> GetAllClientOrders(int clientId)
        {
            return await _context
                .OrderVlaggenEnMasten.Where(o => o.KlantId == clientId)
                .ToListAsync();
        }

        public async Task<
            IEnumerable<OrderVlaggenEnMastenRegelsModel>
        > GetOrderBedrukteVlaggenRowsAsync(int orderId)
        {
            return await _context
                .OrderVlaggenEnMastenRegels.Where(r => r.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<int> GetMaxOrderIdAsync()
        {
            return await _context.OrderVlaggenEnMasten.MaxAsync(o => (int?)o.OrderId) ?? 0;
        }
    }
}

