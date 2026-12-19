
using EduPlatform.Application.DTOs.Auth;
using EduPlatform.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace EduPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) 
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<SendCodeResponse>> RegisterAsync(
            [FromBody] RegisterRequest dto)
        {
            var result = await _authService.RegisterAsync(dto);

            return Ok(result);
        }

        [HttpPost("verify-email")]
        public async Task<ActionResult<AuthResponse>> VerifyEmailAsync(
            [FromBody] VerifyEmailRequest dto)
        {
            var result = await _authService.VerifyEmailAsync(dto);

            return Ok(result);
        }

        [HttpPost("resend-email-verification-code")]
        public async Task<ActionResult<SendCodeResponse>> ResendEmailVerificationCodeAsync(
            [FromBody] ResendCodeRequest dto)
        {
            var result = await _authService.
                ResendEmailVerificationCodeAsync(dto);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<SendCodeResponse>> LoginAsync(
            [FromBody] LoginRequest dto)
        {
            var result =  await _authService.LoginAsync(dto);

            return Ok(result);
        }

        [HttpPost("resend-login-code")]
        public async Task<ActionResult<SendCodeResponse>> ResendLoginCodeAsync(
            [FromBody] ResendCodeRequest dto)
        {
            var result = await _authService.ResendLoginCodeAsync(dto);
            return Ok(result);
        }

        [HttpPost("verify-login-code")]
        public async Task<ActionResult<AuthResponse>> VerifyLoginCodeAsync(
            [FromBody] VerifyLoginCodeRequest dto)
        {
            var result = await _authService.VerifyLoginCodeAsync(dto);

            return Ok(result);
        }
    }
}
