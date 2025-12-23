using Microsoft.AspNetCore.Mvc;
using reka.bet_web.ViewModels;
using reka.bet_web.Services;

namespace reka.bet_web.Controllers
{
    public class TournamentsController : Controller  
    {
        private readonly RekaBetApiService _apiService;
        private readonly ILogger<TournamentsController> _logger;

        public TournamentsController(RekaBetApiService apiService, ILogger<TournamentsController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(TournamentFilterModel filters)
        {
            try
            {
                var model = new TournamentsViewModel
                {
                    // Ana liste verisi
                    Filters = filters,
                    
                    // Dropdown seçenekleri
                    Games = await _apiService.GetGamesListAsync(),
                    Organizers = await _apiService.GetOrganizersListAsync(),
                    
                    // Sidebar widget verileri (anasayfadan yeniden kullan)
                    UpcomingMatches = await _apiService.GetUpcomingMatchesAsync(5),
                    RecentTournaments = await _apiService.GetRecentTournamentsAsync(),
                    UpcomingTournaments = await _apiService.GetUpcomingTournamentsAsync()
                };
                
                // Turnuva listesini filtrelerle al
                var listResponse = await _apiService.GetTournamentsListAsync(filters);
                model.Tournaments = listResponse.Tournaments;
                model.Pagination = listResponse.Pagination;

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading tournaments page");
                
                // Hata durumunda boş model dön
                var emptyModel = new TournamentsViewModel
                {
                    Filters = filters,
                    Tournaments = new List<TournamentListItem>(),
                    Games = new List<GameOption>(),
                    Organizers = new List<OrganizerOption>(),
                    UpcomingMatches = new List<UpcomingMatchViewModel>(),
                    RecentTournaments = new List<TournamentViewModel>(),
                    UpcomingTournaments = new List<TournamentViewModel>()
                };
                
                return View(emptyModel);
            }
        }
    }
}
