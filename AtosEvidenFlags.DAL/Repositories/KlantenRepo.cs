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
        _context.SaveChanges();
        return;
    }

    public async Task<WerknemersModel> GetClientAsync(string employeeEmail)
    {
        return await _context.WerknemersModel.FirstOrDefaultAsync(e =>
            e.Werknemer == employeeEmail
        );
    }

    public async Task<WerknemersModel> GetEmployeeAsync(string employeeEmail)
    {
        return await _context.WerknemersModel.FirstOrDefaultAsync(e =>
            e.Werknemer == employeeEmail
        );
    }

    public async Task<IEnumerable<WerknemersModel>> GetAllEmployeesAsync()
    {
        return await _context.WerknemersModel.ToListAsync();
    }

    public async Task<bool> CreateEmployeeAsync(WerknemersModel employee)
    {
        _context.WerknemersModel.Add(employee);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateEmployeeAsync(WerknemersModel employee)
    {
        _context.WerknemersModel.Update(employee);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteEmployeeAsync(int employeeId)
    {
        var employee = await GetEmployeeAsync(employeeId);
        if (employee == null)
        {
            return false;
        }
        _context.WerknemersModel.Remove(employee);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<WerknemersModel> GetEmployeeInfo(WerknemersModel employee)
    {
        return await _context.WerknemersModel.FirstOrDefaultAsync(e =>
            e.WerknemerId == employee.WerknemerId && e.Werknemer == employee.Werknemer
        );
    }
}
