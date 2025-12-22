using System.Text.Json;
using System.Text;

namespace reka.bet_web.Services
{
    public class AdminApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AdminApiService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _apiBaseUrl;

        public AdminApiService(HttpClient httpClient, IConfiguration configuration, ILogger<AdminApiService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000/api";
        }

        private void AddAuthorizationHeader()
        {
            // Get token from session
            var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
            
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        #region Listing Operations

        public async Task<List<UserDto>> GetUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/admin/list/users");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                return JsonSerializer.Deserialize<List<UserDto>>(json, options) ?? new List<UserDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users from admin API");
                return new List<UserDto>();
            }
        }

        public async Task<List<TournamentDto>> GetTournamentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/admin/list/tournaments");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                return JsonSerializer.Deserialize<List<TournamentDto>>(json, options) ?? new List<TournamentDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching tournaments from admin API");
                return new List<TournamentDto>();
            }
        }

        public async Task<List<MatchDto>> GetMatchesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/admin/list/matches");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                return JsonSerializer.Deserialize<List<MatchDto>>(json, options) ?? new List<MatchDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching matches from admin API");
                return new List<MatchDto>();
            }
        }

        public async Task<List<TeamDto>> GetTeamsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/admin/list/teams");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                return JsonSerializer.Deserialize<List<TeamDto>>(json, options) ?? new List<TeamDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching teams from admin API");
                return new List<TeamDto>();
            }
        }

        public async Task<List<PendingItemDto>> GetPendingApprovalsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/admin/list/pending");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                return JsonSerializer.Deserialize<List<PendingItemDto>>(json, options) ?? new List<PendingItemDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pending approvals from admin API");
                return new List<PendingItemDto>();
            }
        }

        #endregion

        #region CRUD Operations

        public async Task<ApiResponse> CreateEntityAsync(string entityType, object data, string role)
        {
            try
            {
                // Add JWT token to header
                AddAuthorizationHeader();
                
                // Merge role into data object
                var dataDict = JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(data));
                dataDict["role"] = role;
                
                var json = JsonSerializer.Serialize(dataDict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var request = new HttpRequestMessage(HttpMethod.Post, $"{_apiBaseUrl}/admin/crud/{entityType}")
                {
                    Content = content
                };
                
                var response = await _httpClient.SendAsync(request);
                var responseJson = await response.Content.ReadAsStringAsync();
                
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<ApiResponse>(responseJson, options) ?? new ApiResponse { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating {EntityType}", entityType);
                return new ApiResponse { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse> UpdateEntityAsync(string entityType, int id, object data, string role)
        {
            try
            {
                // Add JWT token to header
                AddAuthorizationHeader();
                
                // Merge id and role into data object
                var dataDict = JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(data));
                dataDict["id"] = id;
                dataDict["role"] = role;
                
                var json = JsonSerializer.Serialize(dataDict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var request = new HttpRequestMessage(HttpMethod.Put, $"{_apiBaseUrl}/admin/crud/{entityType}")
                {
                    Content = content
                };
                
                var response = await _httpClient.SendAsync(request);
                var responseJson = await response.Content.ReadAsStringAsync();
                
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<ApiResponse>(responseJson, options) ?? new ApiResponse { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating {EntityType} with ID {Id}", entityType, id);
                return new ApiResponse { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse> DeleteEntityAsync(string entityType, int id, string role)
        {
            try
            {
                // Add JWT token to header
                AddAuthorizationHeader();
                
                var payload = new { id, role };
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var request = new HttpRequestMessage(HttpMethod.Delete, $"{_apiBaseUrl}/admin/crud/{entityType}")
                {
                    Content = content
                };
                
                var response = await _httpClient.SendAsync(request);
                var responseJson = await response.Content.ReadAsStringAsync();
                
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<ApiResponse>(responseJson, options) ?? new ApiResponse { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting {EntityType} with ID {Id}", entityType, id);
                return new ApiResponse { Success = false, Message = ex.Message };
            }
        }

        #endregion

        #region Approval System

        public async Task<ApiResponse> ApproveOrRejectAsync(string type, int id, string decision)
        {
            try
            {
                // Add JWT token to header
                AddAuthorizationHeader();
                
                var payload = new { type, id, decision };
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/admin/approve", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<ApiResponse>(responseJson, options) ?? new ApiResponse { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing approval for {Type} ID {Id}", type, id);
                return new ApiResponse { Success = false, Message = ex.Message };
            }
        }

        #endregion
    }

    #region DTOs

    public class UserDto
    {
        public int UserId { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public decimal CuzdanBakiyesi { get; set; }
        public bool AktifMi { get; set; }
        public DateTime KayitTarihi { get; set; }
    }

    public class TournamentDto
    {
        public int TurnuvaId { get; set; }
        public string Isim { get; set; } = string.Empty;
        public string OyunAdi { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public decimal? OdulHavuzu { get; set; }
        public string? Konum { get; set; }
        public string OnayDurumu { get; set; } = string.Empty;
    }

    public class MatchDto
    {
        public int MacId { get; set; }
        public int TurnuvaId { get; set; }
        public string? TurnuvaAdi { get; set; }
        public int Takim1Id { get; set; }
        public string? Takim1Adi { get; set; }
        public int Takim2Id { get; set; }
        public string? Takim2Adi { get; set; }
        public DateTime PlanlananTarih { get; set; }
        public string? CanliYayinUrl { get; set; }
        public string MacDurumu { get; set; } = string.Empty;
        public int? SkorTakim1 { get; set; }
        public int? SkorTakim2 { get; set; }
        public string OnayDurumu { get; set; } = string.Empty;
    }

    public class TeamDto
    {
        public int TakimId { get; set; }
        public string Isim { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Bolge { get; set; }
        public string OnayDurumu { get; set; } = string.Empty;
    }

    public class PendingItemDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string RequestedBy { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string Action { get; set; } = string.Empty; // "create", "update", "delete"
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }

    #endregion
}
