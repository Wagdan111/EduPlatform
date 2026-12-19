using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.DTOs.Auth
{
    public class SendCodeResponse
    {
        public string Message { get; set; } = string.Empty;

        public int ResendAvailableInSeconds  {get;  set;} 

        public int ExpiresInSeconds { get;  set;} 
    }
}
