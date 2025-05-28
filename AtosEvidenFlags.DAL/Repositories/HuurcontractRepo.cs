using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories;

public class HuurcontractRepo : IHuurcontractRepo
{
    private readonly ApplicationDbContext _context;

    public HuurcontractRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HuurcontractModel?> GetContractAsync(int huurcontractId)
    {
        return await _context
            .Huurcontract.Include(h => h.Huurcontractregels)
            .Include(h => h.Klant)
            .Include(h => h.Werknemer)
            .FirstOrDefaultAsync(h => h.HuurcontractId == huurcontractId);
    }

    public async Task<List<HuurcontractModel>> GetContractsByClientIdAsync(int klantId)
    {
        return await _context
            .Huurcontract.Where(h => h.KlantId == klantId)
            .Include(h => h.Huurcontractregels)
            .ToListAsync();
    }

    public async Task<int?> AddContractAsync(HuurcontractModel huurcontract)
    {
        _context.Huurcontract.Add(huurcontract);
        await _context.SaveChangesAsync();
        return huurcontract.HuurcontractId;
    }

    public async Task UpdateContractAsync(HuurcontractModel huurcontract)
    {
        _context.Huurcontract.Update(huurcontract);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteContractAsync(int huurcontractId)
    {
        var contract = await _context.Huurcontract.FindAsync(huurcontractId);
        if (contract != null)
        {
            _context.Huurcontract.Remove(contract);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetMaxContractIdAsync()
    {
        return await _context.Huurcontract.MaxAsync(r => (int?)r.HuurcontractId) ?? 0;
    }

    public async Task<List<HuurcontractRegelsModel>> GetContractRegelsAsync(int contractId)
    {
        return await _context.HuurcontractRegels   
                         .Where(r => r.HuurcontractId == contractId)
                         .OrderBy(r => r.Sorteervolgorde)
                         .ToListAsync();
    }
}
