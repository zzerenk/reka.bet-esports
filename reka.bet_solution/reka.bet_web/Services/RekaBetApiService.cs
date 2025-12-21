using System.Text.Json;
using reka.bet_web.ViewModels;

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
        private readonly string _apiBaseUrl;

        public RekaBetApiService(HttpClient httpClient, IConfiguration configuration, ILogger<RekaBetApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000/api";
            
            // Configure JSON options for case-insensitive deserialization
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
            );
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

        #region Betting Operations

        /// <summary>
        /// Place a new bet coupon
        /// </summary>
        public async Task<ApiResponse<int>> PlaceBetAsync(BetRequest request)
        {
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

        #endregion
    }

    #region Request/Response Models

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

    #endregion
}
