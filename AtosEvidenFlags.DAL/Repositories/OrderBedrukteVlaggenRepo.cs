namespace AtosEvidenFlags.DAL.Repositories;

using System.Collections.Generic;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;
using AtosEvidenFlags.DAL.Interfaces;

public class OrderBedrukteVlaggenRepo : IOrderBedrukteVlaggenRepo
{
    private readonly ApplicationDbContext _context;

    public OrderBedrukteVlaggenRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderBedrukteVlaggenModel?> GetOrderAsync(int orderId)
    {
        return await _context
            .OrderBedrukteVlaggen.Include(o => o.OrderBedrukteVlaggenRegelsModel)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }

    public async Task AddOrderAsync(OrderBedrukteVlaggenModel order)
    {
        _context.OrderBedrukteVlaggen.Add(order);
        await _context.SaveChangesAsync();
        return;
    }

    public async Task<List<OrderBedrukteVlaggenModel>> GetAllOrdersAsync()
    {
        return await _context.OrderBedrukteVlaggen.ToListAsync();
    }

    public async Task DeleteOrderAsync(int orderId)
    {
        var order = await _context.OrderBedrukteVlaggen.FindAsync(orderId);
        if (order == null)
            return;

        _context.OrderBedrukteVlaggen.Remove(order);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateOrderAsync(OrderBedrukteVlaggenModel order)
    {
        var trackedEntity = _context.ChangeTracker.Entries<OrderBedrukteVlaggenModel>()
        .FirstOrDefault(e => e.Entity.OrderId == order.OrderId);

        if (trackedEntity != null)
        {
            trackedEntity.State = EntityState.Detached;
        }

        _context.OrderBedrukteVlaggen.Update(order);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<OrderBedrukteVlaggenModel?> GetOrderBedrukteVlaggenByIdAsync(int orderId)
    => await _context.OrderBedrukteVlaggen
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

    public async Task<IEnumerable<OrderBedrukteVlaggenRegelsModel>> GetOrderBedrukteVlaggenRowsAsync(int orderId)
        => await _context.OrderBedrukteVlaggenRegels
                .Where(r => r.OrderId == orderId)
                .ToListAsync();
}
