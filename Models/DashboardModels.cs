using System.Collections.Generic;

namespace OverDriveXWpf.Models
{
    public class DashboardResponse
    {
        public string username { get; set; } = "";
        public int level { get; set; }
        public int xp { get; set; }
        public int total_tournaments { get; set; }
        public GlobalStats stats { get; set; } = new();
        public List<MatchHistory> last_matches { get; set; } = new();
        public FriendStats friends { get; set; } = new();
        public string? avatar_url { get; set; }
        public List<GameStats> game_stats { get; set; } = new();
    }

    public class GlobalStats
    {
        public int global_elo { get; set; } = 1000;
        public string global_rank { get; set; } = "Unranked";
        public int total_wins { get; set; }
        public int total_losses { get; set; }
        public int total_matches { get; set; }
    }

    public class GameStats
    {
        public string game_name { get; set; } = "";
        public string rank { get; set; } = "Unranked";
        public int elo { get; set; } = 1000;
        public int wins { get; set; }
        public int losses { get; set; }
        public string? game_slug { get; set; }
    }

    public class MatchHistory
    {
        public string id { get; set; } = "";
        public string game_name { get; set; } = "";
        public string result { get; set; } = ""; // WIN or LOSS
        public int elo_before { get; set; }
        public int elo_after { get; set; }
        public string created_at { get; set; } = "";
    }

    public class FriendStats
    {
        public int total { get; set; }
        public int online { get; set; }
        public int pending { get; set; }
    }
}
