using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace AtosEvidenFlags.MSTests
{
	public class AuthManager : IAuthManager
	{
		private readonly List<WerknemersModel> werknemers;

		public AuthManager()
		{
			var hasher = new PasswordHasher<WerknemersModel>();

			werknemers = new List<WerknemersModel>
			{
				new WerknemersModel
				{
					WerknemerId = 1,
					Werknemer = "Alice Bakker",
					Ondergetekende = "Alice Bakker",
					Password = hasher.HashPassword(null, "password123"),
					Admin = true
				},
				new WerknemersModel
				{
					WerknemerId = 2,
					Werknemer = "Bob Jansen",
					Ondergetekende = "Bob Jansen",
					Password = hasher.HashPassword(null, "securepass456"),
					Admin = false
				},
				new WerknemersModel
				{
					WerknemerId = 3,
					Werknemer = "Carol Visser",
					Ondergetekende = "Carol Visser",
					Password = hasher.HashPassword(null, "mypassword789"),
					Admin = false
				},
				new WerknemersModel
				{
					WerknemerId = 4,
					Werknemer = "David de Vries",
					Ondergetekende = "David de Vries",
					Password = hasher.HashPassword(null, "adminpass321"),
					Admin = true
				},
			};
		}

		public List<WerknemersModel> GetAll()
		{
			return werknemers;
		}

		public async Task<WerknemersModel?> GetWerknemerById(int werknemerId)
		{
			return await Task.FromResult(
				werknemers.FirstOrDefault(w => w.WerknemerId == werknemerId)
			);
		}

		public WerknemersModel? GetWerknemerByName(string name)
		{
			return werknemers.FirstOrDefault(w => w.Werknemer.Equals(name, StringComparison.OrdinalIgnoreCase));
		}
	}
}
