namespace OverDriveXWpf.Models
{
    public class Friend
    {
        public string id { get; set; } = "";
        public string username { get; set; } = "";
        public string rank { get; set; } = "Unranked";
        public int elo { get; set; } = 1000;
        public bool online { get; set; }
        public string? avatar_url { get; set; }
    }

    public class PendingRequest
    {
        public string id { get; set; } = "";
        public string sender_id { get; set; } = "";
        public string username { get; set; } = "";
        public string? avatar_url { get; set; }
    }

    public class FriendActionRequest
    {
        public string request_id { get; set; } = "";
    }

    public class AddFriendRequest
    {
        public string username { get; set; } = "";
    }

    public class GeneralResponse
    {
        public string? msg { get; set; }
    }
}
