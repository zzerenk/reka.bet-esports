using System;
using System.Collections.Generic;

namespace reka.bet_web.ViewModels
{
    // Filtre Modeli (5 filters - NO prize pool)
    public class MatchFilterModel
    {
        public int? Game { get; set; }
        public string? TeamCountry { get; set; }
        public int? Team { get; set; }
        public int? RivalTeam { get; set; }
        public string Time { get; set; } = "past";  // past, live, upcoming
        public string? TimeRange { get; set; } = "last_month";  // last_week, last_month, last_year
        public string SortBy { get; set; } = "date";
        public string SortOrder { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 20;
    }

    // Pagination Bilgisi
    public class MatchPaginationInfo
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public int Limit { get; set; }
    }

    // Takım Bilgisi
    public class TeamInfo
    {
        public int Id { get; set; }
        public string Adi { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public string Ulke { get; set; } = null!;
    }

    // Bahis Oranları
    public class OddsInfo
    {
        public decimal Takim1 { get; set; }
        public decimal Takim2 { get; set; }
    }

    // Maç Liste Öğesi
    public class MatchListItem
    {
        public int MacId { get; set; }
        public string TurnuvaAdi { get; set; } = null!;
        public string OyunAdi { get; set; } = null!;
        public string OyunLogo { get; set; } = null!;
        public TeamInfo Takim1 { get; set; } = null!;
        public TeamInfo Takim2 { get; set; } = null!;
        public string Durum { get; set; } = null!; // Canli, Baslamadi, Bitti
        public DateTime MacTarihi { get; set; }
        public int? SkorTakim1 { get; set; }
        public int? SkorTakim2 { get; set; }
        public int AnlikIzleyici { get; set; }
        public OddsInfo Oranlar { get; set; } = null!;
    }

    // Takım Seçenekleri (Dropdown için)
    public class TeamOption
    {
        public int TakimId { get; set; }
        public string Isim { get; set; } = null!;
        public string? LogoUrl { get; set; }
        public string? Ulke { get; set; }
    }

    // Top Match (Sidebar Widget için)
    public class TopMatchItem
    {
        public int MacId { get; set; }
        public string TurnuvaAdi { get; set; } = null!;
        public string Takim1Adi { get; set; } = null!;
        public string? Takim1Logo { get; set; }
        public string Takim2Adi { get; set; } = null!;
        public string? Takim2Logo { get; set; }
        public string Durum { get; set; } = null!;
        public int? SkorTakim1 { get; set; }
        public int? SkorTakim2 { get; set; }
        public int IzleyiciSayisi { get; set; }
        public DateTime MacTarihi { get; set; }
    }

    // Ana Sayfa ViewModel'i
    public class MatchesViewModel
    {
        public List<MatchListItem> Matches { get; set; } = new();
        public MatchFilterModel Filters { get; set; } = new();
        public MatchPaginationInfo Pagination { get; set; } = new();
        public List<GameOption> Games { get; set; } = new();
        public List<TeamOption> Teams { get; set; } = new();
        
        // Sidebar Widgets
        public List<MatchViewModel> LiveMatches { get; set; } = new();  // Reuse from HomeViewModel
        public List<TopMatchItem> TopMatches { get; set; } = new();
    }
}
