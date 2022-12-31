using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature.Auth;

namespace Odorem.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LogninService _logninService;

        public AuthController(LogninService logninService)
        {
            _logninService = logninService;
        }

        [HttpGet("authenticateAccess/{user}/{pass}")]
        public IActionResult AuthenticateAccess(string user, string pass)
        {
            var result = _logninService.AuthenticateAccess(user, pass);
            return Ok(result);
        }
    }
}
