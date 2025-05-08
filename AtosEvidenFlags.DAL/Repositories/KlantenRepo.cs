namespace AtosEvidenFlags.DAL.Repositories;

using System.Collections.Generic;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

public class KlantenRepo : IKlantenRepo
{
    private readonly ApplicationDbContext _context;

    public KlantenRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KlantModel> GetClientAsync(int clientID)
    {
        KlantModel? client = await _context
            .Klant.Include(k => k.Factuur)
            .Include(k => k.Herinnering)
            .Include(k => k.Huurcontract)
            .Include(k => k.OrderBedrukteVlaggen)
            .Include(k => k.PrijsopgaveBedrukteVlaggenModel)
            .Include(k => k.PrijsopgaveVlaggenEnMastenModel)
            .Include(k => k.OrderVlaggenEnMastenModel)
            .FirstOrDefaultAsync(k => k.KlantId == clientID);

        if (client == null)
        {
            client = new KlantModel();
        }

        return client;
    }

    public async Task AddClientAsync(KlantModel client)
    {
        _context.Klant.Add(client);
        await _context.SaveChangesAsync();
        return;
    }

    public async Task<List<KlantModel>> GetAllClientsAsync()
    {
        return await _context.Klant.ToListAsync();
    }

    public async Task DeleteClientAsync(int clientId)
    {
        var client = await _context.Klant.FindAsync(clientId);
        if (client == null)
            return;

        _context.Klant.Remove(client);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateClientAsync(KlantModel client)
    {
        _context.Klant.Update(client);
        return await _context.SaveChangesAsync() > 0;
    }
}
