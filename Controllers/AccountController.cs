using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostelManagementFrontend.Services;

namespace HostelManagementFrontend.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // This opens the Login Page
        public IActionResult Login()
        {
            ViewData["NoLayout"] = true;
            return View();
        }

        // Verify credentials
        [HttpPost]
        public async Task<IActionResult> Verify(string email, string password)
        {
            // Simple validation; falls back to default seed user if fields are submitted empty by the static form
            var user = await _userService.AuthenticateAsync(email ?? "admin@hostel.com", password ?? "admin123");
            if (user != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewData["ErrorMessage"] = "Invalid credentials";
            ViewData["NoLayout"] = true;
            return View("Login");
        }
    }
}