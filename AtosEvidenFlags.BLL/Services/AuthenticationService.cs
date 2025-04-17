using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AtosEvidenFlags.BLL.Implementations
{
	public class AuthenticationService : IAuthenticationService
	{
		//private readonly IClientRepository _clientRepository;
		private readonly IAuthManager _authManager;
		private readonly IPasswordHasher<WerknemersModel> _passwordHasher;

		//public AuthenticationService(IClientRepository clientRepository, IPasswordHasher<WerknemersModel> passwordHasher)
		//{
		//	_clientRepository = clientRepository;
		//	_passwordHasher = passwordHasher;
		//}
		public AuthenticationService(IAuthManager authManager, IPasswordHasher<WerknemersModel> passwordHasher)
		{
			this._authManager = authManager;
			this._passwordHasher = passwordHasher;
		}

		public async Task<WerknemersDTO> AuthenticateAsync(int werknemerId, string password)
		{
			if (werknemerId <= 0)
			{
				throw new ArgumentException("Werknemer ID must be a positive number.");
			}

			if (string.IsNullOrWhiteSpace(password))
			{
				throw new ArgumentException("Password cannot be empty.");
			}

			var user = await _authManager.GetByIdAsync(werknemerId);

			if (user == null)
			{
				throw new ArgumentException($"User with ID {werknemerId} not found.");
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
				Admin = user.Admin
			};
		}

	}
}
