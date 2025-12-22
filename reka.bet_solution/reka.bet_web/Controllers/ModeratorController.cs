using Microsoft.AspNetCore.Mvc;
using reka.bet_web.Services;

namespace reka.bet_web.Controllers
{
    public class ModeratorController : Controller
    {
        private readonly AdminApiService _adminService;
        private readonly ILogger<ModeratorController> _logger;

        public ModeratorController(AdminApiService adminService, ILogger<ModeratorController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        private bool CheckModeratorAuth()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var rol = HttpContext.Session.GetString("Rol");

            if (!userId.HasValue || (rol != "moderator" && rol != "admin"))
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
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
        }

        public IActionResult Panel()
        {
            if (!CheckModeratorAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            return View();
        }

        public async Task<IActionResult> Tournaments()
        {
            if (!CheckModeratorAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var tournaments = await _adminService.GetTournamentsAsync();
            return View(tournaments);
        }

        public async Task<IActionResult> Matches()
        {
            if (!CheckModeratorAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var matches = await _adminService.GetMatchesAsync();
            return View(matches);
        }

        public async Task<IActionResult> Teams()
        {
            if (!CheckModeratorAuth()) return RedirectToAction("Login", "Auth");
            SetViewBagUserInfo();
            
            var teams = await _adminService.GetTeamsAsync();
            return View(teams);
        }

        #region API Actions

        [HttpPost]
        public async Task<IActionResult> CreateEntity([FromBody] CreateEntityRequest request)
        {
            if (!CheckModeratorAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.CreateEntityAsync(request.EntityType, request.Data, "moderator");
                return Json(new { success = result.Success, message = result.Message, isPending = true });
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
            if (!CheckModeratorAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.UpdateEntityAsync(request.EntityType, request.Id, request.Data, "moderator");
                return Json(new { success = result.Success, message = result.Message, isPending = true });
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
            if (!CheckModeratorAuth()) return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var result = await _adminService.DeleteEntityAsync(request.EntityType, request.Id, "moderator");
                return Json(new { success = result.Success, message = result.Message, isPending = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting entity");
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion
    }
}
