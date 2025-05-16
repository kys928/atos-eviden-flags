using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;

namespace AtosEvidenFlags.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly IEmployeeManager _employeeManager;

        public EmployeeService(
            EmployeeRepository employeeRepository,
            IEmployeeManager employeeManager
        )
        {
            _employeeManager = employeeManager;
            _employeeRepository = employeeRepository;
        }

        public async Task CreateEmployeeAsync(
            int employeeId,
            string employeeName,
            string employeeSigner,
            string password,
            bool isAdmin
        )
        {
            WerknemersModel employee = new WerknemersModel
            {
                WerknemerId = employeeId,
                Werknemer = employeeName,
                Ondergetekende = employeeSigner,
                Password = password,
                Admin = isAdmin,
            };
            if (!ValidateFields(employee))
            {
                throw new ArgumentException(
                    "One or more fields exceed their maximum allowed length."
                );
            }

            await _employeeRepository.CreateEmployeeAsync(employee);
        }

        private bool ValidateFields(object employee)
        {
            var properties = employee.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var maxLengthAttr =
                    prop.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault()
                    as MaxLengthAttribute;

                if (maxLengthAttr != null)
                {
                    var value = prop.GetValue(employee) as string;
                    if (value != null && value.Length > maxLengthAttr.Length)
                    {
                        Console.WriteLine(
                            $"Property {prop.Name} exceeds max length of {maxLengthAttr.Length}."
                        );
                        return false;
                    }
                }
            }

            return true;
        }

        public async Task<WerknemersDTO> GetClientInfoAsync(int employeeId)
        {
            return await Task.Run(() =>
            {
                if (employeeId < 1)
                {
                    throw new InvalidOperationException("ID cannot be negative");
                }

                var employee = _employeeManager.GetEmployeeById(employeeId);
                if (employee == null)
                {
                    throw new ArgumentException($"Client with ID {employeeId} not found.");
                }

                return new WerknemersDTO
                {
                    WerknemerId = employee.WerknemerId,
                    Werknemer = employee.Werknemer,
                    Ondergetekende = employee.Ondergetekende,
                    Admin = employee.Admin,
                };
            });
        }

        public async Task<WerknemersModel> GetEmployeeAsync(int employeeId)
        {
            return await _employeeRepository.GetEmployeeAsync(employeeId);
        }

        public async Task<WerknemersModel> GetEmployeeAsync(string employeeEmail)
        {
            return await _employeeRepository.GetEmployeeAsync(employeeEmail);
        }

        public async Task<IEnumerable<WerknemersModel>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllEmployeesAsync();
        }

        public async Task<bool> CreateEmployeeAsync(WerknemersModel employee)
        {
            return await _employeeRepository.CreateEmployeeAsync(employee);
        }

        public async Task<bool> UpdateEmployeeAsync(WerknemersModel employee)
        {
            return await _employeeRepository.UpdateEmployeeAsync(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            return await _employeeRepository.DeleteEmployeeAsync(employeeId);
        }

        public async Task<WerknemersModel> GetEmployeeInfo(WerknemersModel employee)
        {
            return await _employeeRepository.GetEmployeeInfo(employee);
        }
    }
}
