using System;
using System.Collections.Generic;

namespace reka.bet_web.ViewModels
{
    // Filtre Modeli
    public class TournamentFilterModel
    {
        public int? Game { get; set; }
        public int? Organizer { get; set; }
        public string? Time { get; set; } // ongoing, upcoming, past
        public string? Search { get; set; }
        public string SortBy { get; set; } = "event_date";
        public string SortOrder { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 20;
    }

    // Pagination Bilgisi
    public class PaginationInfo
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public int Limit { get; set; }
    }

    // Turnuva Liste Öğesi
    public class TournamentListItem
    {
        public int TurnuvaId { get; set; }
        public string TurnuvaAdi { get; set; } = null!;
        public string OyunAdi { get; set; } = null!;
        public int OyunId { get; set; }
        public string Logo { get; set; } = null!;
        public string Organizator { get; set; } = null!;
        public int PeakIzleyici { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public string Durum { get; set; } = null!; // Devam Ediyor, Yaklaşan, Bitti
        public int ToplamMacSayisi { get; set; }
    }

    // Oyun Seçenekleri
    public class GameOption
    {
        public int OyunId { get; set; }
        public string Isim { get; set; } = null!;
        public string? LogoUrl { get; set; }
    }

    // Organizatör Seçenekleri
    public class OrganizerOption
    {
        public int OrganizatorId { get; set; }
        public string Isim { get; set; } = null!;
        public string? LogoUrl { get; set; }
    }

    // Ana Sayfa ViewModel'i
    public class TournamentsViewModel
    {
        public List<TournamentListItem> Tournaments { get; set; } = new();
        public TournamentFilterModel Filters { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
        public List<GameOption> Games { get; set; } = new();
        public List<OrganizerOption> Organizers { get; set; } = new();
        
        // Sidebar Widgets (Ana sayfadan yeniden kullanıyoruz)
        public List<UpcomingMatchViewModel> UpcomingMatches { get; set; } = new();
        public List<TournamentViewModel> RecentTournaments { get; set; } = new();
        public List<TournamentViewModel> UpcomingTournaments { get; set; } = new();
    }
}
