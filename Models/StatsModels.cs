using System.Collections.Generic;

namespace OverDriveXWpf.Models
{
    public class StatsResponse
    {
        public GlobalStatsSummary global { get; set; } = new();
        public List<GameStatSummary> game_stats { get; set; } = new();
    }

    public class GlobalStatsSummary
    {
        public int total_wins { get; set; }
        public int total_losses { get; set; }
        public int total_matches { get; set; }
        public int global_elo { get; set; } = 1000;
        public string global_rank { get; set; } = "Unranked";
    }

    public class GameStatSummary
    {
        public string game_name { get; set; } = "";
        public string game_slug { get; set; } = "";
        public int elo { get; set; } = 1000;
        public string rank { get; set; } = "Unranked";
        public int wins { get; set; }
        public int losses { get; set; }
    }
}
