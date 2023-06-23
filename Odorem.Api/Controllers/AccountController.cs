using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature.Auth;
using Odorem.Api.Feature.Auth.Dtos;
using Odorem.Api.Odorem;

namespace Odorem.Api.Controllers
{
    public class AccountController : ControllerBase
    {
        //private readonly UserManager<ApplicationUserDto> _userManager;
        //private readonly SignInManager<ApplicationUserDto> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly LogninService _logninService;

        public AccountController(LogninService logninService)
        {
            _logninService = logninService;
        }

        private readonly DB_OdoremContext _OdoremContext;

        //[HttpPost("signup")]
        //public async Task<IActionResult> SignUp([FromBody] SignUpDto signUpDto)
        //{
        //    var result = await _logninService.SignUpAsync(signUpDto);

        //    if (result.Succeeded)
        //    {
        //        return Ok(result.Succeeded);
        //    }

        //    return Unauthorized();
        //}

        [HttpPost("Authenticate")]
        [AllowAnonymous]
        public async Task<IActionResult> Authenticate([FromBody] SignUpDto signUpDto)
        {
            //var authenticated = _GestionFondosContext.tbUsuarios.Where(x=>x.Usuario == user.Username && x.Apellido == user.Password);

            var result = await _logninService.LoginAsync(signUpDto);
            return Ok();
            //DateTime expire = DateTime.Now;
            ////if (authenticated != null)
            ////{
            //    var tokenHandler = new JwtSecurityTokenHandler();
            //    var key = Encoding.ASCII.GetBytes(_configuration.GetSection("JwtSettings:JwtSecretKey").Value);
            //    var tokenDescriptor = new SecurityTokenDescriptor
            //    {
            //        NotBefore = expire,
            //        //Issuer = _configuration.GetSection("JwtSettings:Issuer").Value,
            //        Audience = _configuration.GetSection("JwtSettings:Audience").Value,
            //        Expires = expire.AddDays(1),
            //        //DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration.GetSection("JwtSettings:ExpirationInMinutes").Value)),
            //        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            //    };
            //    var token = tokenHandler.CreateToken(tokenDescriptor);
            //    var tokenString = tokenHandler.WriteToken(token);

            //    return Ok(new { token = tokenString });
            //}
            //else
            //{
            //    return Unauthorized();
            //}
        }

        //[HttpPost("LogIn")]
        //public async Task<IActionResult> LogIn([FromBody] SignUpDto signUpDto)
        //{
        //    var result = await accountRepository.LoginAsync(signUpDto);
        //    if (string.IsNullOrEmpty(result))
        //    {
        //        return Unauthorized();
        //    }
        //    return Ok(result);

        //}

    }
}
