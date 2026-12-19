using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JwtTestController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public ActionResult<string> Test()
        {
           return Ok("You are authenticated successfully.");
        }
    }
}
