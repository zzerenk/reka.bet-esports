using Microsoft.AspNetCore.Mvc;
using reka.bet_web.ViewModels;
using reka.bet_web.Services;

namespace reka.bet_web.Controllers
{
    public class MatchesController : Controller
    {
        private readonly RekaBetApiService _apiService;
        private readonly ILogger<MatchesController> _logger;

        public MatchesController(RekaBetApiService apiService, ILogger<MatchesController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(MatchFilterModel filters)
        {
            try
            {
                var model = new MatchesViewModel
                {
                    Filters = filters,
                    
                    // Dropdown seçenekleri
                    Games = await _apiService.GetGamesListAsync(),
                    Teams = await _apiService.GetTeamsListAsync(),
                    
                    // Sidebar widget verileri
                    LiveMatches = await _apiService.GetLiveMatchesAsync(),
                    TopMatches = await _apiService.GetTopMatchesAsync(5)
                };
                
                // Maç listesini filtrelerle al
                var listResponse = await _apiService.GetMatchesListAsync(filters);
                model.Matches = listResponse.Matches;
                model.Pagination = listResponse.Pagination;

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading matches page");
                
                // Hata durumunda boş model dön
                var emptyModel = new MatchesViewModel
                {
                    Filters = filters,
                    Matches = new List<MatchListItem>(),
                    Games = new List<GameOption>(),
                    Teams = new List<TeamOption>(),
                    LiveMatches = new List<MatchViewModel>(),
                    TopMatches = new List<TopMatchItem>()
                };
                
                return View(emptyModel);
            }
        }
    }
}
