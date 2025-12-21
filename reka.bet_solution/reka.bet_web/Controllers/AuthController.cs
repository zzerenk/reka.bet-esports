using Microsoft.AspNetCore.Mvc;
using reka.bet_web.Services;
using System.Text.Json;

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
                // Call Python API for authentication
                using var httpClient = new HttpClient();
                var loginData = new { kullaniciAdi, sifre };
                var content = new StringContent(
                    JsonSerializer.Serialize(loginData),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await httpClient.PostAsync("http://localhost:5000/api/auth/login", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody, new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });

                    if (loginResponse?.Success == true && loginResponse.User != null)
                    {
                        // Store user data in session
                        HttpContext.Session.SetInt32("UserId", loginResponse.User.UserId);
                        HttpContext.Session.SetString("KullaniciAdi", loginResponse.User.KullaniciAdi);
                        HttpContext.Session.SetString("Rol", loginResponse.User.Rol);
                        HttpContext.Session.SetString("Token", loginResponse.User.Token);
                        HttpContext.Session.SetString("Bakiye", loginResponse.User.Bakiye.ToString("N2"));

                        // Role-based redirect
                        if (loginResponse.User.Rol == "admin")
                        {
                            return RedirectToAction("Dashboard", "Admin");
                        }
                        else if (loginResponse.User.Rol == "moderator")
                        {
                            return RedirectToAction("Dashboard", "Moderator");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }

                ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error");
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
                // Call Python API for registration
                using var httpClient = new HttpClient();
                var registerData = new { kullaniciAdi, email, sifre, uyelikTipi };
                var content = new StringContent(
                    JsonSerializer.Serialize(registerData),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await httpClient.PostAsync("http://localhost:5000/api/auth/register", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var registerResponse = JsonSerializer.Deserialize<RegisterResponse>(responseBody, new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });

                    if (registerResponse?.Success == true)
                    {
                        ViewBag.SuccessMessage = "Kayıt başarılı! Giriş yapabilirsiniz.";
                        return View("Login");
                    }
                }

                ViewBag.ErrorMessage = "Kayıt başarısız. Bu kullanıcı adı veya email zaten kullanılıyor olabilir.";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register error");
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

    // Response models
    public class LoginResponse
    {
        public bool Success { get; set; }
        public UserDto? User { get; set; }
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string KullaniciAdi { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public decimal Bakiye { get; set; }
        public string Token { get; set; } = null!;
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
    }
}
