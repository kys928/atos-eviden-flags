using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AtosEvidenFlags.DAL.Repositories
{
    public class FactuurRepo : IFactuurRepo
    {
        private readonly ApplicationDbContext _context;

        public FactuurRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<FactuurModel?> GetFactuurByIdAsync(int factuurId)
        {
            return await _context
                .Factuur.Include(f => f.Factuurregels)
                .Include(f => f.Klant)
                .FirstOrDefaultAsync(f => f.FactuurId == factuurId);
        }

        public async Task<List<FactuurModel>> GetAllFacturenAsync()
        {
            return await _context.Factuur.Include(f => f.Klant).ToListAsync();
        }

        public async Task<List<FactuurModel>> GetFacturenByKlantIdAsync(int klantId)
        {
            return await _context
                .Factuur.Where(f => f.KlantId == klantId)
                .Include(f => f.Factuurregels)
                .ToListAsync();
        }

        public async Task AddFactuurAsync(FactuurModel factuur)
        {
            await _context.Factuur.AddAsync(factuur);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFactuurAsync(FactuurModel factuur)
        {
            _context.Factuur.Update(factuur);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFactuurAsync(int factuurId)
        {
            var factuur = await _context.Factuur.FindAsync(factuurId);
            if (factuur != null)
            {
                _context.Factuur.Remove(factuur);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<FactuurModel>> SearchFacturenAsync(string searchTerm)
        {
            return await _context
                .Factuur.Where(f =>
                    (f.Factuurnummer != null && f.Factuurnummer.ToString()!.Contains(searchTerm))
                    || (f.FactuurNaam != null && f.FactuurNaam.Contains(searchTerm))
                    || (f.FactuurReferentie != null && f.FactuurReferentie.Contains(searchTerm))
                    || (f.EmailAdres != null && f.EmailAdres.Contains(searchTerm))
                )
                .Include(f => f.Klant)
                .ToListAsync();
        }

        //public async Task<List<FactuurModel>> SearchFacturenAsync(string searchTerm)
        //{
        //    return await _context
        //        .Factuur.Where(f =>
        //            f.Factuurnummer.ToString()!.Contains(searchTerm)
        //            || f.FactuurNaam!.Contains(searchTerm)
        //            || f.FactuurReferentie!.Contains(searchTerm)
        //            || f.EmailAdres!.Contains(searchTerm)
        //        )
        //        .Include(f => f.Klant)
        //        .ToListAsync();
        //}

        public async Task<List<FactuurRegelsModel>> GetFactuurRegelsAsync(int factuurId)
        {
            return await _context.FactuurRegels.Where(r => r.FactuurId == factuurId).ToListAsync();
        }
    }
}
