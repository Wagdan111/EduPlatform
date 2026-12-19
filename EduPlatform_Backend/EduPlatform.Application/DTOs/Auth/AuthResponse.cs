using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Auth
{
    public class AuthResponse
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
        public DateTimeOffset ExpiresAt { get; set; }
        public int UserId { get; set; }
    }
}
