using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace AtosEvidenFlags.MSTests
{
    public class AuthManager : IAuthManager
    {
        private readonly List<WerknemersModel> werknemers;

        public AuthManager()
        {
            var hasher = new PasswordHasher<WerknemersModel>();
            var dummyUser = new WerknemersModel();

            werknemers = new List<WerknemersModel>
            {
                new WerknemersModel
                {
                    WerknemerId = 1,
                    Werknemer = "Alice Bakker",
                    Ondergetekende = "Alice Bakker",
                    Password = hasher.HashPassword(dummyUser, "password123"),
                    Admin = true,
                },
                new WerknemersModel
                {
                    WerknemerId = 2,
                    Werknemer = "Bob Jansen",
                    Ondergetekende = "Bob Jansen",
                    Password = hasher.HashPassword(dummyUser, "securepass456"),
                    Admin = false,
                },
                new WerknemersModel
                {
                    WerknemerId = 3,
                    Werknemer = "Carol Visser",
                    Ondergetekende = "Carol Visser",
                    Password = hasher.HashPassword(dummyUser, "mypassword789"),
                    Admin = false,
                },
                new WerknemersModel
                {
                    WerknemerId = 4,
                    Werknemer = "David de Vries",
                    Ondergetekende = "David de Vries",
                    Password = hasher.HashPassword(dummyUser, "adminpass321"),
                    Admin = true,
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
            return werknemers.FirstOrDefault(w =>
                w.Werknemer.Equals(name, StringComparison.OrdinalIgnoreCase)
            );
        }
    }
}
