using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;
using System.Globalization;

namespace reka.bet_web.Services
{
    public class AdminApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AdminApiService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _apiBaseUrl;
        private readonly JsonSerializerOptions _jsonOptions;

        public AdminApiService(HttpClient httpClient, IConfiguration configuration, ILogger<AdminApiService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000/api";

            // GÜÇLÜ JSON AYARLARI (Users'ta çalıştıran mantık)
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString,
                WriteIndented = true
            };

            // Hata Önleyici Dönüştürücüler (Şart!)
            _jsonOptions.Converters.Add(new CustomIntConverter());
            _jsonOptions.Converters.Add(new CustomBooleanConverter());
            _jsonOptions.Converters.Add(new CustomDecimalConverter());
        }

        private void AddAuthorizationHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<T>> GetListAsync<T>(string endpoint)
        {
            AddAuthorizationHeader();
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/admin/list/{endpoint}");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching {endpoint}");
                return new List<T>();
            }
        }

        // LIST METHODS
        public async Task<List<UserDto>> GetUsersAsync() => await GetListAsync<UserDto>("users");
        public async Task<List<TournamentDto>> GetTournamentsAsync() => await GetListAsync<TournamentDto>("tournaments");
        public async Task<List<MatchDto>> GetMatchesAsync() => await GetListAsync<MatchDto>("matches");
        public async Task<List<TeamDto>> GetTeamsAsync() => await GetListAsync<TeamDto>("teams");
        public async Task<List<PendingItemDto>> GetPendingApprovalsAsync() => await GetListAsync<PendingItemDto>("pending");

        // CRUD METHODS
        public async Task<ApiResponse> CreateEntityAsync(string entityType, object data, string role)
        {
            return await SendRequest(HttpMethod.Post, $"{_apiBaseUrl}/admin/crud/{entityType}", data, role);
        }

        public async Task<ApiResponse> UpdateEntityAsync(string entityType, int id, object data, string role)
        {
            return await SendRequest(HttpMethod.Put, $"{_apiBaseUrl}/admin/crud/{entityType}", data, role, id);
        }

        public async Task<ApiResponse> DeleteEntityAsync(string entityType, int id, string role)
        {
            return await SendRequest(HttpMethod.Delete, $"{_apiBaseUrl}/admin/crud/{entityType}", null, role, id);
        }

        public async Task<ApiResponse> ApproveOrRejectAsync(string type, int id, string decision)
        {
            AddAuthorizationHeader();
            try
            {
                var payload = new { type, id, decision };
                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/admin/approve", content);
                return JsonSerializer.Deserialize<ApiResponse>(await response.Content.ReadAsStringAsync(), _jsonOptions) ?? new ApiResponse { Success = false };
            }
            catch (Exception ex) { return new ApiResponse { Success = false, Message = ex.Message }; }
        }

        // Helper
        private async Task<ApiResponse> SendRequest(HttpMethod method, string url, object? data, string role, int? id = null)
        {
            AddAuthorizationHeader();
            try
            {
                var dict = data != null ? JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(data)) : new Dictionary<string, object>();
                if (dict != null)
                {
                    dict["role"] = role;
                    if (id.HasValue) dict["id"] = id.Value;
                }

                var request = new HttpRequestMessage(method, url);
                if (dict != null)
                    request.Content = new StringContent(JsonSerializer.Serialize(dict), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ApiResponse>(json, _jsonOptions) ?? new ApiResponse { Success = false };
            }
            catch (Exception ex)
            {
                return new ApiResponse { Success = false, Message = ex.Message };
            }
        }
    }

    #region CUSTOM CONVERTERS
    public class CustomIntConverter : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o)
        {
            if (r.TokenType == JsonTokenType.Number) return (int)r.GetDouble();
            if (r.TokenType == JsonTokenType.String && int.TryParse(r.GetString(), out int i)) return i;
            return 0;
        }
        public override void Write(Utf8JsonWriter w, int v, JsonSerializerOptions o) => w.WriteNumberValue(v);
    }
    public class CustomBooleanConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o)
        {
            if (r.TokenType == JsonTokenType.True) return true;
            if (r.TokenType == JsonTokenType.False) return false;
            if (r.TokenType == JsonTokenType.String) { var s = r.GetString()?.ToLower(); return s == "true" || s == "t" || s == "1"; }
            if (r.TokenType == JsonTokenType.Number) return r.GetDouble() != 0;
            return false;
        }
        public override void Write(Utf8JsonWriter w, bool v, JsonSerializerOptions o) => w.WriteBooleanValue(v);
    }
    public class CustomDecimalConverter : JsonConverter<decimal>
    {
        public override decimal Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o)
        {
            if (r.TokenType == JsonTokenType.Number) return r.GetDecimal();
            if (r.TokenType == JsonTokenType.String && decimal.TryParse(r.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d)) return d;
            return 0m;
        }
        public override void Write(Utf8JsonWriter w, decimal v, JsonSerializerOptions o) => w.WriteNumberValue(v);
    }
    #endregion

    #region DTOs (Veritabanı İle Uyumlu İsimler)

    public class UserDto
    {
        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("kullanici_adi")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("rol")]
        public string Rol { get; set; } = string.Empty;

        [JsonPropertyName("uyelik_tipi")]
        public string UyelikTipi { get; set; } = string.Empty;

        // DÜZELTME 1: Decimal? (Nullable) yaptık. Veri null veya bozuk gelirse patlamaz.
        [JsonPropertyName("bakiye")]
        public decimal? CuzdanBakiyesi { get; set; }

        // DÜZELTME 2: Bool? (Nullable) yaptık.
        [JsonPropertyName("aktif_mi")]
        public bool? AktifMi { get; set; }

        // DÜZELTME 3: DateTime? (Nullable) yaptık. 
        // Eğer veritabanında tarih boşsa veya format bozuksa 'null' olarak kabul eder, hata vermez.
        [JsonPropertyName("kayit_tarihi")]
        public DateTime? KayitTarihi { get; set; }
    }

    public class TournamentDto
    {
        [JsonPropertyName("turnuva_id")]
        public int TurnuvaId { get; set; }

        [JsonPropertyName("isim")]
        public string Isim { get; set; } = string.Empty;

        [JsonPropertyName("oyun_adi")]
        public string OyunAdi { get; set; } = string.Empty;

        [JsonPropertyName("lig_logo_url")] // Python sorgusunda "as lig_logo_url" dedik
        public string? LogoUrl { get; set; }

        [JsonPropertyName("baslangic_tarihi")]
        public DateTime? BaslangicTarihi { get; set; }

        [JsonPropertyName("bitis_tarihi")]
        public DateTime? BitisTarihi { get; set; }

        // Konum yok, kaldırdık.
        [JsonPropertyName("onay_durumu")]
        public string OnayDurumu { get; set; } = string.Empty;

        [JsonPropertyName("aktif_mi")]
        public bool AktifMi { get; set; }
    }

    public class MatchDto
    {
        [JsonPropertyName("mac_id")] public int MacId { get; set; }
        [JsonPropertyName("turnuva_id")] public int TurnuvaId { get; set; }
        [JsonPropertyName("turnuva_adi")] public string? TurnuvaAdi { get; set; }
        [JsonPropertyName("takim1_id")] public int Takim1Id { get; set; }
        [JsonPropertyName("takim1_adi")] public string? Takim1Adi { get; set; }
        [JsonPropertyName("takim2_id")] public int Takim2Id { get; set; }
        [JsonPropertyName("takim2_adi")] public string? Takim2Adi { get; set; }
        [JsonPropertyName("planlanan_tarih")] public DateTime PlanlananTarih { get; set; }
        [JsonPropertyName("mac_durumu")] public string MacDurumu { get; set; } = "";
        [JsonPropertyName("format")] public string? Format { get; set; }
        [JsonPropertyName("onay_durumu")] public string OnayDurumu { get; set; } = "";
        [JsonPropertyName("canli_yayin_url")] public string? CanliYayinUrl { get; set; }
    }

    public class TeamDto
    {
        [JsonPropertyName("takim_id")] public int TakimId { get; set; }
        [JsonPropertyName("isim")] public string Isim { get; set; } = "";
        [JsonPropertyName("logo_url")] public string? LogoUrl { get; set; }

        [JsonPropertyName("kisaltma")] // Python artık 'kisaltma' dönüyor
        public string? Kisaltma { get; set; }

        [JsonPropertyName("onay_durumu")] public string OnayDurumu { get; set; } = "";
    }

    public class PendingItemDto
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("type")] public string Type { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("requested_by")] public string RequestedBy { get; set; } = "";
        [JsonPropertyName("request_date")] public DateTime RequestDate { get; set; }
        [JsonPropertyName("action")] public string Action { get; set; } = "";
    }

    public class ApiResponse
    {
        [JsonPropertyName("success")] public bool Success { get; set; }
        [JsonPropertyName("message")] public string? Message { get; set; }
        [JsonPropertyName("data")] public object? Data { get; set; }
    }
    #endregion
}