using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> Login()
        {
            _logger.LogInformation("Login page accessed.");

            if (HttpContext.Session.GetString("UserId") != null)
            {
                _logger.LogInformation("User already logged in. Redirecting to Klanten page.");
                return RedirectToAction("Klanten", "Klanten");
            }

            // Ensure test user exists
            /* WerknemersModel testEmployee = new WerknemersModel */
            /* { */
            /*     Werknemer = "Ivan", */
            /*     Password = "FlagsAreMyLife", */
            /*     Admin = true, */
            /*     Ondergetekende = "Test Admin", */
            /* }; */
            /* WerknemersModel testNonAdmin = new WerknemersModel */
            /* { */
            /*     Werknemer = "Giuseppe", */
            /*     Password = "FlagsArePartlyMyLife", */
            /*     Admin = false, */
            /*     Ondergetekende = "Test User", */
            /* }; */

            /* await _employeeService.CreateEmployeeAsync(testEmployee); */
            /* await _employeeService.CreateEmployeeAsync(testNonAdmin); */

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
    }
}
