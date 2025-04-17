using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;

namespace AtosEvidenFlags.MSTests
{
	public class AuthManager : IAuthManager
	{
		public List<WerknemersModel> werknemers;

		public AuthManager()
		{
			werknemers = new List<WerknemersModel>
			{
				new WerknemersModel
				{
					WerknemerId = 1,
					Werknemer = "Alice Bakker",
					Ondergetekende = "Alice Bakker",
					Password = "password123",
					Admin = true
				},
				new WerknemersModel
				{
					WerknemerId = 2,
					Werknemer = "Bob Jansen",
					Ondergetekende = "Bob Jansen",
					Password = "securepass456",
					Admin = false
				},
				new WerknemersModel
				{
					WerknemerId = 3,
					Werknemer = "Carol Visser",
					Ondergetekende = "Carol Visser",
					Password = "mypassword789",
					Admin = false
				},
				new WerknemersModel
				{
					WerknemerId = 4,
					Werknemer = "David de Vries",
					Ondergetekende = "David de Vries",
					Password = "adminpass321",
					Admin = true
				},
			};
		}

		public List<WerknemersModel> GetAll()
		{
			return werknemers;
		}

		public WerknemersModel? GetWerknemerById(int werknemerId)
		{
			return werknemers.FirstOrDefault(w => w.WerknemerId == werknemerId);
		}

		public WerknemersModel? GetWerknemerByName(string name)
		{
			return werknemers.FirstOrDefault(w => w.Werknemer.Equals(name, StringComparison.OrdinalIgnoreCase));
		}
	}
}
