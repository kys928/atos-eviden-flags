namespace AtosEvidenFlags.BLL.Interfaces;

using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.DTO;

public interface IEmployeeService
{
    Task CreateEmployeeAsync(WerknemersModel employee);
    Task<WerknemersModel> GetEmployeeAsync(int employeeId);
    Task<WerknemersModel> GetEmployeeAsync(string employeeEmail);
    Task<List<WerknemersDTO>> GetAllEmployeesAsync();
    Task<bool> UpdateEmployeeAsync(WerknemersModel employee);
    Task<bool> DeleteEmployeeAsync(int employeeId);
}
