using AtosEvidenFlags.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Interfaces
{
	public interface IEmployeeRepository
	{
		Task<WerknemersModel> GetEmployeeAsync(int employeeId);
		Task<WerknemersModel> GetEmployeeAsync(string employeeEmail);
		Task<IEnumerable<WerknemersModel>> GetAllEmployeesAsync();
		Task<bool> CreateEmployeeAsync(WerknemersModel employee);
		Task<bool> UpdateEmployeeAsync(WerknemersModel employee);
		Task<bool> DeleteEmployeeAsync(int employeeId);
		Task<WerknemersModel> GetEmployeeInfo(WerknemersModel employee);
	}
}
