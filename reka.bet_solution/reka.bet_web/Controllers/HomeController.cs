using Microsoft.AspNetCore.Mvc;
using reka.bet_web.ViewModels;
using reka.bet_web.Services;

namespace reka.bet_web.Controllers
{
    public class HomeController : Controller
    {
        private readonly RekaBetApiService _apiService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(RekaBetApiService apiService, ILogger<HomeController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Set ViewBag data for navbar (replace with actual user data when auth is implemented)
                ViewBag.WalletBalance = "1,250.00";
                ViewBag.UserEmail = "demo@reka.bet";

                // Fetch data from Python API
                var model = new HomeViewModel
                {
                    LiveMatches = await _apiService.GetLiveMatchesAsync(),
                    OngoingTournaments = await _apiService.GetOngoingTournamentsAsync(),
                    UpcomingTournaments = await _apiService.GetUpcomingTournamentsAsync(),
                    RecentTournaments = await _apiService.GetRecentTournamentsAsync(),
                    TopTeams = await _apiService.GetTopTeamsAsync(10),
                    RecentMatches = await _apiService.GetRecentMatchesAsync() // ⭐ NEW
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page");
                
                // Return view with empty data on error
                var emptyModel = new HomeViewModel
                {
                    LiveMatches = new List<MatchViewModel>(),
                    OngoingTournaments = new List<TournamentViewModel>(),
                    UpcomingTournaments = new List<TournamentViewModel>(),
                    RecentTournaments = new List<TournamentViewModel>(),
                    TopTeams = new List<TeamStatsViewModel>(),
                    RecentMatches = new List<MatchViewModel>() // ⭐ NEW
                };
                
                return View(emptyModel);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
