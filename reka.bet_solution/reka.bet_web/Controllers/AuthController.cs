using Microsoft.AspNetCore.Mvc;
using reka.bet_web.Services;

namespace reka.bet_web.Controllers
{
    public class AuthController : Controller
    {
        private readonly RekaBetApiService _apiService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(RekaBetApiService apiService, ILogger<AuthController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, redirect to home
            if (HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                ViewBag.ErrorMessage = "Lütfen tüm alanları doldurun.";
                return View();
            }

            try
            {
                // Call Python API via RekaBetApiService
                var loginResponse = await _apiService.LoginAsync(kullaniciAdi, sifre);

                if (loginResponse?.Success == true && loginResponse.User != null)
                {
                    var user = loginResponse.User;

                    // Store user data in session
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("KullaniciAdi", user.KullaniciAdi);
                    HttpContext.Session.SetString("Email", user.Email);
                    HttpContext.Session.SetString("Rol", user.Rol);
                    HttpContext.Session.SetString("UyelikTipi", user.UyelikTipi);
                    HttpContext.Session.SetString("Token", user.Token);
                    HttpContext.Session.SetString("Bakiye", user.Bakiye.ToString("N2"));

                    _logger.LogInformation("User {Username} logged in successfully with role {Role}", user.KullaniciAdi, user.Rol);

                    // Role-based redirect
                    if (user.Rol.Equals("admin", StringComparison.OrdinalIgnoreCase))
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                    else if (user.Rol.Equals("moderator", StringComparison.OrdinalIgnoreCase))
                    {
                        return RedirectToAction("Panel", "Moderator");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                // Login failed
                ViewBag.ErrorMessage = loginResponse?.Message ?? "Kullanıcı adı veya şifre hatalı.";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for user {Username}", kullaniciAdi);
                ViewBag.ErrorMessage = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string kullaniciAdi, string email, string sifre, string sifreTekrar, string uyelikTipi = "standart")
        {
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sifre))
            {
                ViewBag.ErrorMessage = "Lütfen tüm alanları doldurun.";
                return View();
            }

            if (sifre != sifreTekrar)
            {
                ViewBag.ErrorMessage = "Şifreler eşleşmiyor.";
                return View();
            }

            try
            {
                // Call Python API via RekaBetApiService
                var registerResponse = await _apiService.RegisterAsync(kullaniciAdi, email, sifre, uyelikTipi);

                if (registerResponse?.Success == true)
                {
                    _logger.LogInformation("User {Username} registered successfully with ID {UserId}", kullaniciAdi, registerResponse.UserId);
                    ViewBag.SuccessMessage = registerResponse.Message ?? "Kayıt başarılı! Giriş yapabilirsiniz.";
                    return View("Login");
                }

                // Registration failed
                ViewBag.ErrorMessage = registerResponse?.Message ?? "Kayıt başarısız. Bu kullanıcı adı veya email zaten kullanılıyor olabilir.";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register error for user {Username}", kullaniciAdi);
                ViewBag.ErrorMessage = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return View();
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
