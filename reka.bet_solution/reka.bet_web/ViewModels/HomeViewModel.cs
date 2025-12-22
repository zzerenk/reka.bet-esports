namespace reka.bet_web.ViewModels
{
    public class HomeViewModel
    {
        public List<MatchViewModel> LiveMatches { get; set; } = null!;
        public List<TournamentViewModel> OngoingTournaments { get; set; } = null!;
        public List<TournamentViewModel> UpcomingTournaments { get; set; } = null!;
        public List<TournamentViewModel> RecentTournaments { get; set; } = null!;
        public List<TeamStatsViewModel> TopTeams { get; set; } = null!;
        public List<MatchViewModel> RecentMatches { get; set; } = null!; // ⭐ NEW: Son tamamlanmış maçlar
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
        public string MacDurumu { get; set; } = null!; // "Baslamadi", "Canli", "Bitti", "Iptal"
        public DateTime MacTarihi { get; set; }
        public decimal Oran1 { get; set; } // Takim1 kazanma oranı
        public decimal Oran2 { get; set; } // Takim2 kazanma oranı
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
        public bool CanliMi { get; set; } // Database: canli_mi boolean
        public int ToplamMacSayisi { get; set; }
    }

    public class TeamStatsViewModel
    {
        public int TakimId { get; set; }
        public string TakimAdi { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public int Puan { get; set; }
        public int Galibiyet { get; set; }
        public int Maglubiyet { get; set; }
        // ❌ BERABERLIK REMOVED - Not in database schema
        public int OynananMac { get; set; }
        public int Averaj { get; set; } // Database: averaj field
        public string GrupAdi { get; set; } = null!; // Database: grup_adi
    }
}
