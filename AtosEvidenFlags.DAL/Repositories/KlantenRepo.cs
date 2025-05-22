namespace AtosEvidenFlags.DAL.Repositories;

using System.Collections.Generic;
using System.Threading.Tasks;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.EntityFrameworkCore;

public class KlantenRepo : IKlantenRepo
{
    private readonly ApplicationDbContext _context;

    public KlantenRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KlantModel?> GetClientAsync(int clientID)
    {
        KlantModel? client = await _context
            .Klant.Include(k => k.Factuur)
            .Include(k => k.Herinnering)
            .Include(k => k.Huurcontract)
            .Include(k => k.OrderBedrukteVlaggen)
            .Include(k => k.PrijsopgaveBedrukteVlaggen)
            .Include(k => k.PrijsopgaveVlaggenEnMasten)
            .Include(k => k.OrderVlaggenEnMasten)
            .FirstOrDefaultAsync(k => k.KlantId == clientID);

        if (client == null)
        {
            client = new KlantModel();
        }

        return client;
    }

    public async Task<KlantModel?> GetClientAsync(string clientName)
    {
        KlantModel? client = await _context
            .Klant.Include(k => k.Factuur)
            .Include(k => k.Herinnering)
            .Include(k => k.Huurcontract)
            .Include(k => k.OrderBedrukteVlaggen)
            .Include(k => k.PrijsopgaveBedrukteVlaggen)
            .Include(k => k.PrijsopgaveVlaggenEnMasten)
            .Include(k => k.OrderVlaggenEnMasten)
            .FirstOrDefaultAsync(k => k.Naam == clientName);

        return client;
    }

    public async Task<int?> AddClientAsync(KlantModel client)
    {
        _context.Klant.Add(client);
        await _context.SaveChangesAsync();

        KlantModel? newClient = await GetClientAsync(client.Naam!);

        if (newClient == null)
        {
            throw new ArgumentNullException("Client not saved properly");
        }

        return newClient.KlantId!;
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

    public async Task UpdateClientAsync(KlantModel client)
    {
        _context.Klant.Update(client);
        await _context.SaveChangesAsync();
        return;
    }
}
