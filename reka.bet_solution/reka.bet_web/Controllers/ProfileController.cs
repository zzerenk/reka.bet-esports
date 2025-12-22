using Microsoft.AspNetCore.Mvc;

namespace reka.bet_web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(ILogger<ProfileController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                _logger.LogWarning("Unauthorized access attempt to Profile page");
                return RedirectToAction("Login", "Auth");
            }

            // Pass session data to view via ViewBag
            ViewBag.UserId = userId.Value;
            ViewBag.KullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
            ViewBag.UyelikTipi = HttpContext.Session.GetString("UyelikTipi");
            ViewBag.Bakiye = HttpContext.Session.GetString("Bakiye");
            ViewBag.Token = HttpContext.Session.GetString("Token");

            _logger.LogInformation("User {UserId} accessed profile page", userId.Value);

            return View();
        }
    }
}
