using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IPasswordHasher<WerknemersModel> _passwordHasher;

        public AuthenticationService(
            IEmployeeRepository employeeRepository,
            IPasswordHasher<WerknemersModel> passwordHasher
        )
        {
            this._employeeRepository = employeeRepository;
            this._passwordHasher = passwordHasher;
        }

        public async Task<WerknemersDTO> AuthenticateAsync(string employeeUsername, string password)
        {
            if (string.IsNullOrWhiteSpace(employeeUsername) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Username and password cannot be empty.");
            }

            var user = await _employeeRepository.GetEmployeeAsync(employeeUsername);

            if (user == null)
            {
                throw new ArgumentException("User not found.");
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);

            if (result != PasswordVerificationResult.Success)
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            return new WerknemersDTO
            {
                WerknemerId = user.WerknemerId,
                Werknemer = user.Werknemer,
                Admin = user.Admin,
            };
        }
    }
}

