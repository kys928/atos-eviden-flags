//using System;
//using AtosEvidenFlags.BLL.Implementations;
//using AtosEvidenFlags.BLL.DTO;
//using AtosEvidenFlags.DAL.Models;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;

//namespace AtosEvidenFlags.MSTests.ServicesTests
//{
//	[TestClass]
//	public class AuthenticationServiceTest
//	{
//		private AuthenticationService _authService;
//		private Mock<IPasswordHasher<WerknemersModel>> _passwordHasherMock;

//		[TestInitialize]
//		public void Setup()
//		{
//			_passwordHasherMock = new Mock<IPasswordHasher<WerknemersModel>>();
//			_authService = new AuthenticationService(_passwordHasherMock.Object);
//		}

//		[TestMethod]
//		public void Authenticate_ReturnsNull_WhenUserNotFound()
//		{
//			int werknemerId = 1;
//			string password = "password";

//			var result = _authService.Authenticate(werknemerId, password);

//			Assert.IsNull(result, "Expected result to be null when user is not found.");
//		}

//		[TestMethod]
//		public void Authenticate_ReturnsDTO_WhenPasswordMatches()
//		{
//			var user = new WerknemersModel
//			{
//				WerknemerId = 1,
//				Werknemer = "John Doe",
//				Admin = true,
//				Password = "hashedPassword"
//			};

//			_passwordHasherMock.Setup(p => p.VerifyHashedPassword(user, user.Password, "password"))
//				.Returns(PasswordVerificationResult.Success);

//			var result = _authService.Authenticate(1, "password");

//			Assert.IsNotNull(result, "Expected a valid result when the password matches.");
//			Assert.AreEqual(1, result.WerknemerId);
//			Assert.AreEqual("John Doe", result.Werknemer);
//			Assert.IsTrue(result.Admin);
//		}

//		[TestMethod]
//		public void Authenticate_ReturnsNull_WhenPasswordDoesNotMatch()
//		{
//			var user = new WerknemersModel
//			{
//				WerknemerId = 1,
//				Werknemer = "John Doe",
//				Admin = true,
//				Password = "hashedPassword"
//			};

//			_passwordHasherMock.Setup(p => p.VerifyHashedPassword(user, user.Password, "wrongpassword"))
//				.Returns(PasswordVerificationResult.Failed);

//			var result = _authService.Authenticate(1, "wrongpassword");

//			Assert.IsNull(result, "Expected result to be null when the password does not match.");
//		}

//		[TestMethod]
//		public void Authenticate_ReturnsNull_WhenPasswordIsIncorrect()
//		{
//			var user = new WerknemersModel
//			{
//				WerknemerId = 1,
//				Werknemer = "John Doe",
//				Admin = true,
//				Password = "hashedPassword"
//			};

//			_passwordHasherMock.Setup(p => p.VerifyHashedPassword(user, user.Password, "incorrectPassword"))
//				.Returns(PasswordVerificationResult.Failed);

//			var result = _authService.Authenticate(1, "incorrectPassword");

//			Assert.IsNull(result, "Expected result to be null when password is incorrect.");
//		}
//	}
//}