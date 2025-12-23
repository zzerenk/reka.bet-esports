using Microsoft.AspNetCore.Http;
using reka.bet_web.ViewModels;
using System.Net.Http.Headers;
using System.Text.Json;

namespace reka.bet_web.Services
{
    /// <summary>
    /// Service class to communicate with the Python API backend.
    /// This class handles ALL database operations via HTTP requests.
    /// </summary>
    public class RekaBetApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<RekaBetApiService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _apiBaseUrl;

        public RekaBetApiService(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<RekaBetApiService> logger,
    IHttpContextAccessor httpContextAccessor) // <--- BU PARAMETREYİ EKLEMELİSİN
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000/api";

            // JSON ayarları
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
            );

            // HATANIN ÇIKTIĞI SATIR ARTIK ÇALIŞACAK:
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddAuthorizationHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        #region Match Operations

        /// <summary>
        /// Get all live matches from Python API
        /// </summary>
        public async Task<List<MatchViewModel>> GetLiveMatchesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/matches/live");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var matches = JsonSerializer.Deserialize<List<MatchViewModel>>(json, options);
                return matches ?? new List<MatchViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching live matches from API");
                return new List<MatchViewModel>();
            }
        }

        /// <summary>
        /// Get match by ID
        /// </summary>
        public async Task<MatchViewModel?> GetMatchByIdAsync(int matchId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/matches/{matchId}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                return JsonSerializer.Deserialize<MatchViewModel>(json, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching match {MatchId} from API", matchId);
                return null;
            }
        }

        /// <summary>
        /// Get recent completed matches
        /// </summary>
        public async Task<List<MatchViewModel>> GetRecentMatchesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/matches/recent");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var matches = JsonSerializer.Deserialize<List<MatchViewModel>>(json, options);
                return matches ?? new List<MatchViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching recent matches from API");
                return new List<MatchViewModel>();
            }
        }

        #endregion

        #region Tournament Operations

        /// <summary>
        /// Get ongoing tournaments
        /// </summary>
        public async Task<List<TournamentViewModel>> GetOngoingTournamentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/tournaments/ongoing");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var tournaments = JsonSerializer.Deserialize<List<TournamentViewModel>>(json, options);
                return tournaments ?? new List<TournamentViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching ongoing tournaments from API");
                return new List<TournamentViewModel>();
            }
        }

        /// <summary>
        /// Get upcoming tournaments
        /// </summary>
        public async Task<List<TournamentViewModel>> GetUpcomingTournamentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/tournaments/upcoming");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var tournaments = JsonSerializer.Deserialize<List<TournamentViewModel>>(json, options);
                return tournaments ?? new List<TournamentViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching upcoming tournaments from API");
                return new List<TournamentViewModel>();
            }
        }

        /// <summary>
        /// Get recent tournaments
        /// </summary>
        public async Task<List<TournamentViewModel>> GetRecentTournamentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/tournaments/recent");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var tournaments = JsonSerializer.Deserialize<List<TournamentViewModel>>(json, options);
                return tournaments ?? new List<TournamentViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching recent tournaments from API");
                return new List<TournamentViewModel>();
            }
        }

        #endregion

        #region Team Stats Operations

        /// <summary>
        /// Get top teams leaderboard
        /// </summary>
        public async Task<List<TeamStatsViewModel>> GetTopTeamsAsync(int limit = 10)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/teams/top?limit={limit}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var teams = JsonSerializer.Deserialize<List<TeamStatsViewModel>>(json, options);
                return teams ?? new List<TeamStatsViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top teams from API");
                return new List<TeamStatsViewModel>();
            }
        }

        #endregion

        #region User Operations

        /// <summary>
        /// Get user profile information
        /// </summary>
        public async Task<UserInfo?> GetUserInfoAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/users/{userId}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                return JsonSerializer.Deserialize<UserInfo>(json, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user info for user {UserId}", userId);
                return null;
            }
        }

        /// <summary>
        /// Get wallet transaction history
        /// </summary>
        public async Task<List<CuzdanHareketleri>> GetWalletHistoryAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/wallet/history/{userId}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var history = JsonSerializer.Deserialize<List<CuzdanHareketleri>>(json, options);
                return history ?? new List<CuzdanHareketleri>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching wallet history for user {UserId}", userId);
                return new List<CuzdanHareketleri>();
            }
        }

        /// <summary>
        /// Get user's betting coupons
        /// </summary>
        public async Task<List<Kupon>> GetUserCouponsAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/coupons/user/{userId}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var coupons = JsonSerializer.Deserialize<List<Kupon>>(json, options);
                return coupons ?? new List<Kupon>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching coupons for user {UserId}", userId);
                return new List<Kupon>();
            }
        }

        #endregion

        #region Authentication Operations

        /// <summary>
        /// Authenticate user with username and password
        /// </summary>
        public async Task<LoginResponse?> LoginAsync(string kullaniciAdi, string sifre)
        {
            try
            {
                var loginRequest = new LoginRequest 
                { 
                    KullaniciAdi = kullaniciAdi, 
                    Sifre = sifre 
                };

                var json = JsonSerializer.Serialize(loginRequest, new JsonSerializerOptions 
                { 
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
                });
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/auth/login", content);
                var responseJson = await response.Content.ReadAsStringAsync();

                // Log response for debugging
                _logger.LogInformation("Login API Response: {Response}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Login failed with status code: {StatusCode}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                };

                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseJson, options);
                return loginResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {Username}", kullaniciAdi);
                return null;
            }
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        public async Task<RegisterResponse?> RegisterAsync(string kullaniciAdi, string email, string sifre, string uyelikTipi = "standart")
        {
            try
            {
                var registerRequest = new RegisterRequest
                {
                    KullaniciAdi = kullaniciAdi,
                    Email = email,
                    Sifre = sifre,
                    UyelikTipi = uyelikTipi
                };

                var json = JsonSerializer.Serialize(registerRequest, new JsonSerializerOptions 
                { 
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
                });
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/auth/register", content);
                var responseJson = await response.Content.ReadAsStringAsync();

                // Log response for debugging
                _logger.LogInformation("Register API Response: {Response}", responseJson);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Registration failed with status code: {StatusCode}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };

                var registerResponse = JsonSerializer.Deserialize<RegisterResponse>(responseJson, options);
                return registerResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for user {Username}", kullaniciAdi);
                return null;
            }
        }

        #endregion

        #region Betting Operations

        /// <summary>
        /// Place a new bet coupon
        /// </summary>
        public async Task<ApiResponse<int>> PlaceBetAsync(BetRequest request)
        {
            AddAuthorizationHeader();
            try
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/bets/place", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                };
                
                var result = JsonSerializer.Deserialize<ApiResponse<int>>(responseJson, options);
                return result ?? new ApiResponse<int> { Success = false, Message = "Invalid response" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing bet");
                return new ApiResponse<int> 
                { 
                    Success = false, 
                    Message = ex.Message 
                };
            }
        }

        /// <summary>
        /// Get top organizations by tournament count
        /// </summary>
        public async Task<List<OrganizationViewModel>> GetTopOrganizationsAsync(int limit = 5)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/organizations/top?limit={limit}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var orgs = JsonSerializer.Deserialize<List<OrganizationViewModel>>(json, options);
                return orgs ?? new List<OrganizationViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top organizations");
                return new List<OrganizationViewModel>();
            }
        }

        /// <summary>
        /// Get top games by peak viewers
        /// </summary>
        public async Task<List<GameViewModel>> GetTopGamesAsync(int limit = 5)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/games/top?limit={limit}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var games = JsonSerializer.Deserialize<List<GameViewModel>>(json, options);
                return games ?? new List<GameViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top games");
                return new List<GameViewModel>();
            }
        }

        /// <summary>
        /// Get upcoming matches
        /// </summary>
        public async Task<List<UpcomingMatchViewModel>> GetUpcomingMatchesAsync(int limit = 10)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/matches/upcoming?limit={limit}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var matches = JsonSerializer.Deserialize<List<UpcomingMatchViewModel>>(json, options);
                return matches ?? new List<UpcomingMatchViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching upcoming matches");
                return new List<UpcomingMatchViewModel>();
            }
        }

        /// <summary>
        /// Get tournaments list with filtering and pagination
        /// </summary>
        public async Task<TournamentsListResponse> GetTournamentsListAsync(TournamentFilterModel filters)
        {
            try
            {
                var queryParams = new List<string>();
                
                if (filters.Game.HasValue)
                    queryParams.Add($"game={filters.Game}");
                if (filters.Organizer.HasValue)
                    queryParams.Add($"organizer={filters.Organizer}");
                if (!string.IsNullOrEmpty(filters.Time))
                    queryParams.Add($"time={filters.Time}");
                if (!string.IsNullOrEmpty(filters.Search))
                    queryParams.Add($"search={Uri.EscapeDataString(filters.Search)}");
                
                queryParams.Add($"sort_by={filters.SortBy}");
                queryParams.Add($"sort_order={filters.SortOrder}");
                queryParams.Add($"page={filters.Page}");
                queryParams.Add($"limit={filters.Limit}");
                
                var queryString = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/tournaments/list?{queryString}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var result = JsonSerializer.Deserialize<TournamentsListResponse>(json, options);
                return result ?? new TournamentsListResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching tournaments list");
                return new TournamentsListResponse();
            }
        }

        /// <summary>
        /// Get games list for filter dropdown
        /// </summary>
        public async Task<List<GameOption>> GetGamesListAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/games/list");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var games = JsonSerializer.Deserialize<List<GameOption>>(json, options);
                return games ?? new List<GameOption>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching games list");
                return new List<GameOption>();
            }
        }

        /// <summary>
        /// Get organizers list for filter dropdown
        /// </summary>
        public async Task<List<OrganizerOption>> GetOrganizersListAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/organizers/list");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var orgs = JsonSerializer.Deserialize<List<OrganizerOption>>(json, options);
                return orgs ?? new List<OrganizerOption>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching organizers list");
                return new List<OrganizerOption>();
            }
        }

        /// <summary>
        /// Get matches list with 5 filters and pagination
        /// </summary>
        public async Task<MatchesListResponse> GetMatchesListAsync(MatchFilterModel filters)
        {
            try
            {
                var queryParams = new List<string>();
                
                if (filters.Game.HasValue)
                    queryParams.Add($"game={filters.Game}");
                if (!string.IsNullOrEmpty(filters.TeamCountry))
                    queryParams.Add($"team_country={Uri.EscapeDataString(filters.TeamCountry)}");
                if (filters.Team.HasValue)
                    queryParams.Add($"team={filters.Team}");
                if (filters.RivalTeam.HasValue)
                    queryParams.Add($"rival_team={filters.RivalTeam}");
                
                queryParams.Add($"time={filters.Time}");
                if (!string.IsNullOrEmpty(filters.TimeRange))
                    queryParams.Add($"time_range={filters.TimeRange}");
                
                queryParams.Add($"sort_by={filters.SortBy}");
                queryParams.Add($"sort_order={filters.SortOrder}");
                queryParams.Add($"page={filters.Page}");
                queryParams.Add($"limit={filters.Limit}");
                
                var queryString = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/matches/list?{queryString}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var result = JsonSerializer.Deserialize<MatchesListResponse>(json, options);
                return result ?? new MatchesListResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching matches list");
                return new MatchesListResponse();
            }
        }

        /// <summary>
        /// Get teams list for filter dropdown
        /// </summary>
        public async Task<List<TeamOption>> GetTeamsListAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/teams/list");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var teams = JsonSerializer.Deserialize<List<TeamOption>>(json, options);
                return teams ?? new List<TeamOption>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching teams list");
                return new List<TeamOption>();
            }
        }

        /// <summary>
        /// Get top matches by viewer count
        /// </summary>
        public async Task<List<TopMatchItem>> GetTopMatchesAsync(int limit = 5)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/matches/top?limit={limit}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var topMatches = JsonSerializer.Deserialize<List<TopMatchItem>>(json, options);
                return topMatches ?? new List<TopMatchItem>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top matches");
                return new List<TopMatchItem>();
            }
        }

        #endregion
    }

    #region Request/Response Models
    
    // Matches List Response
    public class MatchesListResponse
    {
        public List<MatchListItem> Matches { get; set; } = new();
        public MatchPaginationInfo Pagination { get; set; } = new();
    }
    
    // Tournaments List Response
    public class TournamentsListResponse
    {
        public List<TournamentListItem> Tournaments { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
    }

    public class BetRequest
    {
        public int KullaniciId { get; set; }
        public decimal BahisTutari { get; set; }
        public decimal ToplamOran { get; set; }
        public List<BetDetail> Detaylar { get; set; } = null!;
    }

    public class BetDetail
    {
        public int MacId { get; set; }
        public string Secim { get; set; } = null!;
        public decimal Oran { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public T? Data { get; set; }
    }

    // Authentication Models
    public class LoginRequest
    {
        public string KullaniciAdi { get; set; } = null!;
        public string Sifre { get; set; } = null!;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public LoginUserDto? User { get; set; }
    }

    public class LoginUserDto
    {
        public int UserId { get; set; }
        public string KullaniciAdi { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public string UyelikTipi { get; set; } = null!;
        public decimal Bakiye { get; set; }
        public string Token { get; set; } = null!;
    }

    public class RegisterRequest
    {
        public string KullaniciAdi { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Sifre { get; set; } = null!;
        public string UyelikTipi { get; set; } = "standart";
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public int? UserId { get; set; }
    }

    #endregion
}
