using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.ReadModel.Users
{
    public class UserAuthInfo
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsEmailVerified { get; set; }

        public bool IsActive { get; set; }
    }
}
