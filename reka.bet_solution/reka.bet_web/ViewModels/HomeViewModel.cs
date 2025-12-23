namespace reka.bet_web.ViewModels
{
    public class HomeViewModel
    {
        public List<MatchViewModel> LiveMatches { get; set; } = null!;
        public List<TournamentViewModel> OngoingTournaments { get; set; } = null!;
        public List<TournamentViewModel> UpcomingTournaments { get; set; } = null!;
        public List<TournamentViewModel> RecentTournaments { get; set; } = null!;
        public List<TeamStatsViewModel> TopTeams { get; set; } = null!;
        public List<MatchViewModel> RecentMatches { get; set; } = null!;
        
        // ⭐ NEW: Ana sayfa için yeni bileşenler
        public List<OrganizationViewModel> TopOrganizations { get; set; } = null!;
        public List<GameViewModel> TopGames { get; set; } = null!;
        public List<UpcomingMatchViewModel> UpcomingMatches { get; set; } = null!;
    }

    public class MatchViewModel
    {
        public int MacId { get; set; }
        public string TurnuvaAdi { get; set; } = null!;
        public int Takim1Id { get; set; }
        public string Takim1Adi { get; set; } = null!;
        public string Takim1Logo { get; set; } = null!;
        public int Takim2Id { get; set; }
        public string Takim2Adi { get; set; } = null!;
        public string Takim2Logo { get; set; } = null!;
        public int? SkorTakim1 { get; set; }
        public int? SkorTakim2 { get; set; }
        public int? KazananTakimId { get; set; }
        public string MacDurumu { get; set; } = null!;
        public DateTime MacTarihi { get; set; }
        public decimal Oran1 { get; set; }
        public decimal Oran2 { get; set; }
        public bool IsLive { get; set; }
        public string? CanliYayinUrl { get; set; }
    }

    public class TournamentViewModel
    {
        public int TurnuvaId { get; set; }
        public string TurnuvaAdi { get; set; } = null!;
        public string OyunAdi { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public bool CanliMi { get; set; }
        public int ToplamMacSayisi { get; set; }
        public int PeakIzleyici { get; set; } // ⭐ NEW
    }

    public class TeamStatsViewModel
    {
        public int TakimId { get; set; }
        public string TakimAdi { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public int Puan { get; set; }
        public int Galibiyet { get; set; }
        public int Maglubiyet { get; set; }
        public int OynananMac { get; set; }
        public int Averaj { get; set; }
        public string GrupAdi { get; set; } = null!;
    }

    // ⭐ NEW: Organizatör ViewModel
    public class OrganizationViewModel
    {
        public int OrganizatorId { get; set; }
        public string OrganizatorName { get; set; } = null!;
        public string LogoUrl { get; set; } = null!;
        public int TournamentCount { get; set; }
    }

    // ⭐ NEW: Oyun ViewModel
    public class GameViewModel
    {
        public int GameId { get; set; }
        public string GameName { get; set; } = null!;
        public string LogoUrl { get; set; } = null!;
        public int PeakViewers { get; set; }
        public int TournamentCount { get; set; }
    }

    // ⭐ NEW: Yaklaşan Maç ViewModel (daha detaylı)
    public class UpcomingMatchViewModel
    {
        public int MacId { get; set; }
        public DateTime PlanlananTarih { get; set; }
        public string Format { get; set; } = null!;
        public string? CanliYayinUrl { get; set; }
        public int Takim1Id { get; set; }
        public string Takim1Adi { get; set; } = null!;
        public string Takim1Logo { get; set; } = null!;
        public int Takim2Id { get; set; }
        public string Takim2Adi { get; set; } = null!;
        public string Takim2Logo { get; set; } = null!;
        public string TurnuvaAdi { get; set; } = null!;
        public string LigAdi { get; set; } = null!;
    }
}
