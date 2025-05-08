using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.BLL.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AtosEvidenFlags.MSTests
{
	[TestClass]
	public class AuthTests
	{
		private IAuthManager? _authManager;
		private AuthService? _authService;

		[TestInitialize]
		public void Setup()
		{
			_authManager = new AuthManager();
			_authService = new AuthService(_authManager);
		}

		// Test login with correct credentials
		[TestMethod]
		public async Task LoginAsync_WithCorrectCredentials_ReturnsTrue()
		{
			// Arrange
			string username = "john.doe";
			string password = "password123";

			// Act
			var result = await _authService!.LoginAsync(username, password);

			// Assert
			Assert.IsTrue(result);
		}

		// Test login with incorrect password
		[TestMethod]
		public async Task LoginAsync_WithIncorrectPassword_ReturnsFalse()
		{
			// Arrange
			string username = "john.doe";
			string password = "wrongpassword";

			// Act
			var result = await _authService!.LoginAsync(username, password);

			// Assert
			Assert.IsFalse(result);
		}

		// Test login with non-existent user
		[TestMethod]
		public async Task LoginAsync_WithNonExistentUsername_ReturnsFalse()
		{
			// Arrange
			string username = "nonexistent";
			string password = "anyPassword";

			// Act
			var result = await _authService!.LoginAsync(username, password);

			// Assert
			Assert.IsFalse(result);
		}

		// Test login with empty username
		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public async Task LoginAsync_WithEmptyUsername_ThrowsArgumentException()
		{
			// Act
			await _authService!.LoginAsync("", "password123");
		}

		// Test login with empty password
		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public async Task LoginAsync_WithEmptyPassword_ThrowsArgumentException()
		{
			// Act
			await _authService!.LoginAsync("john.doe", "");
		}
	}
}*/