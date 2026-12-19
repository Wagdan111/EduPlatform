using EduPlatform.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Infrastructure.Services
{
    public class OtpService : IOtpService
    {
        public string GenerateCode()
        {
            int code = RandomNumberGenerator.GetInt32(100000, 1000000);

            return code.ToString();
        }
    }
}
