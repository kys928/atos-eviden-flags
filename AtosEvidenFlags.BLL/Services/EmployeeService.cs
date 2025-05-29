using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.AspNetCore.Identity;
using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepository;
        private readonly IPasswordHasher<WerknemersModel> _passwordHasher;

        public EmployeeService(
            IEmployeeRepo employeeRepository,
            IPasswordHasher<WerknemersModel> passwordHasher
        )
        {
            _employeeRepository = employeeRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task CreateEmployeeAsync(WerknemersModel employee)
        {
            var newEmployee = new WerknemersModel
            {
                WerknemerId = employee.WerknemerId,
                Password = _passwordHasher.HashPassword(null, employee.Password),
                Werknemer = employee.Werknemer,
                Ondergetekende = employee.Ondergetekende,
                Admin = employee.Admin,
            };
            await _employeeRepository.CreateEmployeeAsync(newEmployee);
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

        //public async Task<WerknemersDTO> GetClientInfoAsync(int employeeId)
        //{
        //    return await Task.Run(() =>
        //    {
        //        if (employeeId < 1)
        //        {
        //            throw new InvalidOperationException("ID cannot be negative");
        //        }

        //        var employee = _employeeManager.GetEmployeeById(employeeId);
        //        if (employee == null)
        //        {
        //            throw new ArgumentException($"Client with ID {employeeId} not found.");
        //        }

        //        return new WerknemersDTO
        //        {
        //            WerknemerId = employee.WerknemerId,
        //            Werknemer = employee.Werknemer,
        //            Ondergetekende = employee.Ondergetekende,
        //            Admin = employee.Admin
        //        };

        //    });

        //}

        public async Task<WerknemersModel> GetEmployeeAsync(int employeeId)
        {
            return await _employeeRepository.GetEmployeeAsync(employeeId);
        }

        public async Task<WerknemersModel> GetEmployeeAsync(string employeeEmail)
        {
            return await _employeeRepository.GetEmployeeAsync(employeeEmail);
        }

        public async Task<List<WerknemersDTO>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return employees.Select(e => new WerknemersDTO(e)).ToList();
        }

        public async Task<bool> UpdateEmployeeAsync(WerknemersModel employee)
        {
            return await _employeeRepository.UpdateEmployeeAsync(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            return await _employeeRepository.DeleteEmployeeAsync(employeeId);
        }
    }
}
