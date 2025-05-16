using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class AuthTests
    {
        private IAuthManager? _authManager;
        private AuthenticationService? _authService;
        private IPasswordHasher<WerknemersModel>? _passwordHasher;

        [TestInitialize]
        public void Setup()
        {
            _authManager = new AuthManager();
            _passwordHasher = new PasswordHasher<WerknemersModel>();
            _authService = new AuthenticationService(_authManager, _passwordHasher);
        }

        [TestMethod]
        public async Task LoginAsync_WithCorrectCredentials_ReturnsUser()
        {
            int id = 1;
            string password = "password123";

            var result = await _authService!.AuthenticateAsync(id, password);

            Assert.IsNotNull(result);
            Assert.AreEqual(id, result.WerknemerId);
        }

        [TestMethod]
        [ExpectedException(typeof(UnauthorizedAccessException))]
        public async Task LoginAsync_WithIncorrectPassword_ThrowsUnauthorized()
        {
            int id = 1;
            string password = "wrongpassword";

            await _authService!.AuthenticateAsync(id, password);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task LoginAsync_WithNonExistentUsername_ThrowsArgumentException()
        {
            int id = 123123;
            string password = "anyPassword";

            await _authService!.AuthenticateAsync(id, password);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task LoginAsync_WithEmptyUsername_ThrowsArgumentException()
        {
            int id = 0;
            await _authService!.AuthenticateAsync(id, "password123");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task LoginAsync_WithEmptyPassword_ThrowsArgumentException()
        {
            await _authService!.AuthenticateAsync(1, "");
        }
    }
}
