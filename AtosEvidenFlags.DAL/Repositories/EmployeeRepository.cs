namespace AtosEvidenFlags.DAL.Repositories
{
    using AtosEvidenFlags.DAL.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AtosEvidenFlags.DAL.Interfaces;

    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WerknemersModel> GetEmployeeAsync(int employeeId)
        {
            return await _context.WerknemersModel.FindAsync(employeeId);
        }
        public async Task<WerknemersModel> GetEmployeeAsync(string employeeEmail)
        {
            return await _context.WerknemersModel.FirstOrDefaultAsync(e => e.Werknemer == employeeEmail);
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
             return await _context.WerknemersModel
                 .FirstOrDefaultAsync(e => e.WerknemerId == employee.WerknemerId && e.Werknemer == employee.Werknemer);
         }
    }
}