using AtosEvidenFlags.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AtosEvidenFlags.Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IAuthenticationService _authenticationService;

        public AccountController(
            ILogger<AccountController> logger,
            IAuthenticationService authenticationService
        )
        {
            _logger = logger;
            _authenticationService = authenticationService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string employeeUsername, string password)
        {
            if (string.IsNullOrWhiteSpace(employeeUsername) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorMessage = "Username and password cannot be empty.";
                return View();
            }

            try
            {
                var user = await _authenticationService.AuthenticateAsync(
                    employeeUsername,
                    password
                );

                HttpContext.Session.SetString("UserId", user.WerknemerId.ToString());
                HttpContext.Session.SetString("UserName", user.Werknemer);
                HttpContext.Session.SetString("IsAdmin", user.Admin.ToString());

                return RedirectToAction("Klanten", "Klanten");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed.");
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }
        }
    }
}
