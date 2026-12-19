
using EduPlatform.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace EduPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailTestController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _environment;

        public EmailTestController(
            IEmailService emailService,
            IWebHostEnvironment environment)
        {
            _emailService = emailService;
            _environment = environment;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] string to)
        {
            // Allow testing only in Development
            if (!_environment.IsDevelopment())
                return NotFound();

            await _emailService.SendEmailAsync(
                to,
                "EduPlatform Email Test",
                "Congratulations! Your email service is working."
            );

            return Ok("Email sent successfully.");
        }
    }
}
