using EduPlatform.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduPlatform.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<SendCodeResponse> RegisterAsync(RegisterRequest dto);

        Task<AuthResponse> VerifyEmailAsync(VerifyEmailRequest dto);

        Task<SendCodeResponse> ResendEmailVerificationCodeAsync(
            ResendCodeRequest dto);

        Task<SendCodeResponse> LoginAsync(LoginRequest dto);

        Task<SendCodeResponse> ResendLoginCodeAsync(
            ResendCodeRequest dto);

        Task<AuthResponse> VerifyLoginCodeAsync(VerifyLoginCodeRequest dto);
    }
}
