using AtosEvidenFlags.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IAuthenticationService _authenticationService;
        private readonly IEmployeeService _employeeService;

        public AccountController(
            ILogger<AccountController> logger,
            IAuthenticationService authenticationService,
            IEmployeeService employeeService
        )
        {
            _logger = logger;
            _authenticationService = authenticationService;
            _employeeService = employeeService;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            _logger.LogInformation("Login page accessed.");

			if (HttpContext.Session.GetString("UserId") != null)
			{
				_logger.LogInformation("User already logged in. Redirecting to Klanten page.");
				return RedirectToAction("Klanten", "Klanten");
			}

            // Ensure test user exists
            //WerknemersModel testEmployee = new WerknemersModel
            //{
            //    WerknemerId = 5,
            //    Werknemer = "Ivan",
            //    Password = "FlagsAreMyLife",
            //    Admin = true,
            //    Ondergetekende = "Test Admin",
            //};
            //WerknemersModel testNonAdmin = new WerknemersModel
            //{
            //    WerknemerId = 6,
            //    Werknemer = "a",
            //    Password = "a",
            //    Admin = false,
            //    Ondergetekende = "Test User",
            //};
			// Ensure test user exists
			var existingEmployee = await _employeeService.GetEmployeeAsync("a");
			if (existingEmployee == null)
			{
				_logger.LogInformation("Test user with username 'a' not found. Creating...");

				WerknemersModel testEmployee = new WerknemersModel
				{
					WerknemerId = 111,
					Werknemer = "a",
					Password = "a",
					Admin = true,
					Ondergetekende = "Test User"
				};

            /* _logger.LogInformation("Test user created successfully."); */

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string employeeUsername, string password)
        {
            _logger.LogInformation("Login attempt with username: {Username}", employeeUsername);

            if (string.IsNullOrWhiteSpace(employeeUsername) || string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("Login failed: Username or password is empty.");
                ViewBag.ErrorMessage = "Username and password cannot be empty.";
                return View();
            }

            try
            {
                _logger.LogInformation("Trying to login");
                var user = await _authenticationService.AuthenticateAsync(
                    employeeUsername,
                    password
                );

                _logger.LogInformation("Login successful for user: {Username}", employeeUsername);

                HttpContext.Session.SetString("UserId", user.WerknemerId.ToString());
                HttpContext.Session.SetString("UserName", user.Werknemer);
                HttpContext.Session.SetString("IsAdmin", user.Admin.ToString());

                return RedirectToAction("Klanten", "Klanten");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for user: {Username}", employeeUsername);
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }
        }

		[AllowAnonymous]
		[HttpPost]
		public IActionResult Logout()
		{
			_logger.LogInformation("User logged out. Clearing session.");

			HttpContext.Session.Clear();

			return RedirectToAction("Login", "Account");
		}
	}
}
