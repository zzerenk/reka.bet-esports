using Microsoft.AspNetCore.Mvc;

namespace reka.bet_web.Controllers
{
    public class ModeratorController : Controller
    {
        private readonly ILogger<ModeratorController> _logger;

        public ModeratorController(ILogger<ModeratorController> logger)
        {
            _logger = logger;
        }

        public IActionResult Panel()
        {
            // Check if user is logged in and is moderator or admin
            var userId = HttpContext.Session.GetInt32("UserId");
            var rol = HttpContext.Session.GetString("Rol");

            if (!userId.HasValue || (rol != "moderator" && rol != "admin"))
            {
                _logger.LogWarning("Unauthorized access attempt to Moderator Panel by user {UserId} with role {Role}", userId, rol);
                return RedirectToAction("Login", "Auth");
            }

            // Pass session data to view
            ViewBag.UserId = userId.Value;
            ViewBag.KullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Bakiye = HttpContext.Session.GetString("Bakiye");
            ViewBag.Rol = rol;

            _logger.LogInformation("Moderator {UserId} accessed moderator panel", userId.Value);

            return View();
        }
    }
}
