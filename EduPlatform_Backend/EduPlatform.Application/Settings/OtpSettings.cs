using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Settings
{
    public class OtpSettings
    {
        public int ExpirationMinutes { get; set; }
        public int ResendCooldownSeconds { get; set; }
        public int MaxAttempts { get; set; }
    }
}
