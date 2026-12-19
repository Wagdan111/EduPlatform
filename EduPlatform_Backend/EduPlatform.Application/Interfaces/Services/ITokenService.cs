using EduPlatform.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Interfaces.Services
{
    public interface ITokenService
    {
        TokenResult GenerateAccessToken(TokenUserData data);
    }
}
