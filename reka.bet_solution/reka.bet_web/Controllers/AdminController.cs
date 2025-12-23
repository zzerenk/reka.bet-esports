using Microsoft.AspNetCore.Mvc;
using reka.bet_web.Services;

namespace reka.bet_web.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminApiService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(AdminApiService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        private bool CheckAdminAuth()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var rol = HttpContext.Session.GetString("Rol");

            if (!userId.HasValue || rol != "admin")
            {
                return false;
            }
            return true;
        }

        private void SetViewBagUserInfo()
        {
            ViewBag.UserId = HttpContext.Session.GetInt32("UserId");
            ViewBag.KullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Bakiye = HttpContext.Session.GetString("Bakiye");
        }

        public IActionResult Index()
        {
            // Redirect /Admin to /Admin/Dashboard
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            if (!CheckAdminAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            return View();
        }

        public async Task<IActionResult> Users()
        {
            if (!CheckAdminAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var users = await _adminService.GetUsersAsync();
            return View(users);
        }

        public async Task<IActionResult> Tournaments()
        {
            if (!CheckAdminAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var tournaments = await _adminService.GetTournamentsAsync();
            return View(tournaments);
        }

        public async Task<IActionResult> Matches()
        {
            if (!CheckAdminAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var matches = await _adminService.GetMatchesAsync();
            return View(matches);
        }

        public async Task<IActionResult> Teams()
        {
            if (!CheckAdminAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var teams = await _adminService.GetTeamsAsync();
            return View(teams);
        }

        public async Task<IActionResult> PendingApprovals()
        {
            if (!CheckAdminAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var pending = await _adminService.GetPendingApprovalsAsync();
            return View(pending);
        }

        #region API Actions

        [HttpPost]
        public async Task<IActionResult> CreateEntity([FromBody] CreateEntityRequest request)
        {
            if (!CheckAdminAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.CreateEntityAsync(request.EntityType, request.Data, "admin");
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating entity");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEntity([FromBody] UpdateEntityRequest request)
        {
            if (!CheckAdminAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.UpdateEntityAsync(request.EntityType, request.Id, request.Data, "admin");
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating entity");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteEntity([FromBody] DeleteEntityRequest request)
        {
            if (!CheckAdminAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.DeleteEntityAsync(request.EntityType, request.Id, "admin");
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting entity");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessApproval([FromBody] ApprovalRequest request)
        {
            if (!CheckAdminAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.ApproveOrRejectAsync(request.Type, request.Id, request.Decision);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing approval");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSeries()
        {
            if (!CheckAdminAuth()) return Json(new List<object>()); // Yetkisizse boş dön

            try
            {
                // AdminApiService içinde 'GetSeriesAsync' olmadığı için generic GetListAsync kullanıyoruz.
                // "series" endpoint'i admin.py'de tanımlı olmalı (önceki adımlarda ekledik).
                var data = await _adminService.GetListAsync<object>("series");
                return Json(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching series");
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTournamentsList()
        {
            if (!CheckAdminAuth()) return Json(new List<object>());

            // Servisten turnuvaları çekip JSON olarak döndürür
            var data = await _adminService.GetTournamentsAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetTeamsList()
        {
            if (!CheckAdminAuth()) return Json(new List<object>());

            // Servisten takımları çekip JSON olarak döndürür
            var data = await _adminService.GetTeamsAsync();
            return Json(data);
        }

        #endregion
    }

    #region Request Models

    public class CreateEntityRequest
    {
        public string EntityType { get; set; } = string.Empty;
        public object Data { get; set; } = new object();
    }

    public class UpdateEntityRequest
    {
        public string EntityType { get; set; } = string.Empty;
        public int Id { get; set; }
        public object Data { get; set; } = new object();
    }

    public class DeleteEntityRequest
    {
        public string EntityType { get; set; } = string.Empty;
        public int Id { get; set; }
    }

    public class ApprovalRequest
    {
        public string Type { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Decision { get; set; } = string.Empty;
    }

    #endregion
}
