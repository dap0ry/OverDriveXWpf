using System.Collections.Generic;

namespace OverDriveXWpf.Models
{
    public class LoginRequest
    {
        public string email { get; set; } = "";
        public string password { get; set; } = "";
    }

    public class RegisterRequest
    {
        public string username { get; set; } = "";
        public string email { get; set; } = "";
        public string password { get; set; } = "";
    }

    public class VerifyRegistrationRequest
    {
        public string email { get; set; } = "";
        public string code { get; set; } = "";
    }

    public class AuthResponse
    {
        public string? msg { get; set; }
        public string? access_token { get; set; }
        public string? username { get; set; }
        public string? role { get; set; }
        public string? user_id { get; set; }
    }
}
