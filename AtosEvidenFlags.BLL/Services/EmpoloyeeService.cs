
// using AtosEvidenFlags.BLL.Interfaces;
// using AtosEvidenFlags.DAL.Models;
// using AtosEvidenFlags.DAL.Repositories;

// namespace AtosEvidenFlags.BLL.Services
// {
//     public class EmployeeService
//     {
//         private readonly EmployeeRepository _employeeRepository;

//         public EmployeeService(EmployeeRepository employeeRepository)
//         {
//             _employeeRepository = employeeRepository;
//         }

//         public async Task<WerknemersModel> GetEmployeeAsync(int employeeId)
//         {
//             return await _employeeRepository.GetEmployeeAsync(employeeId);
//         }

//         public async Task<WerknemersModel> GetEmployeeAsync(string employeeEmail)
//         {
//             return await _employeeRepository.GetEmployeeAsync(employeeEmail);
//         }

//         public async Task<IEnumerable<WerknemersModel>> GetAllEmployeesAsync()
//         {
//             return await _employeeRepository.GetAllEmployeesAsync();
//         }

//         public async Task<bool> CreateEmployeeAsync(WerknemersModel employee)
//         {
//             return await _employeeRepository.CreateEmployeeAsync(employee);
//         }

//         public async Task<bool> UpdateEmployeeAsync(WerknemersModel employee)
//         {
//             return await _employeeRepository.UpdateEmployeeAsync(employee);
//         }

//         public async Task<bool> DeleteEmployeeAsync(int employeeId)
//         {
//             return await _employeeRepository.DeleteEmployeeAsync(employeeId);
//         }

//         public async Task<WerknemersModel> GetEmployeeInfo(WerknemersModel employee)
//         {
//             return await _employeeRepository.GetEmployeeInfo(employee);
//         }
//     }
// }
