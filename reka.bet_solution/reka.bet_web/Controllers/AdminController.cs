using Microsoft.AspNetCore.Mvc;

namespace reka.bet_web.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;

        public AdminController(ILogger<AdminController> logger)
        {
            _logger = logger;
        }

        public IActionResult Dashboard()
        {
            // Check if user is logged in and is admin
            var userId = HttpContext.Session.GetInt32("UserId");
            var rol = HttpContext.Session.GetString("Rol");

            if (!userId.HasValue || rol != "admin")
            {
                _logger.LogWarning("Unauthorized access attempt to Admin Dashboard by user {UserId} with role {Role}", userId, rol);
                return RedirectToAction("Login", "Auth");
            }

            // Pass session data to view
            ViewBag.UserId = userId.Value;
            ViewBag.KullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Bakiye = HttpContext.Session.GetString("Bakiye");

            _logger.LogInformation("Admin {UserId} accessed admin dashboard", userId.Value);

            return View();
        }
    }
}
