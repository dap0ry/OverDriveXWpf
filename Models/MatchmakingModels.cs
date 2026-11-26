using System.Collections.Generic;

namespace OverDriveXWpf.Models
{
    public class MatchmakingJoinRequest
    {
        public List<string> games { get; set; } = new List<string>();
    }

    public class MatchmakingStatusResponse
    {
        public string status { get; set; } = "";
        
        // Fields for "match_found"
        public string? match_id { get; set; }
        public string? game_name { get; set; }
        public string? opponent_name { get; set; }
        public string? opponent_avatar { get; set; }
        public string? opponent_full { get; set; }
        public string? player_full { get; set; }
        public string? player_avatar { get; set; }
    }

    public class MatchmakingReportRequest
    {
        public string match_id { get; set; } = "";
        public string result { get; set; } = ""; // "win" or "loss"
    }
    
    public class MatchmakingBaseResponse
    {
        public string? msg { get; set; }
        public string? status { get; set; }
    }
}
