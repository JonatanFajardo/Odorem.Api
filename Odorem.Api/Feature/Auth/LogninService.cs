using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Odorem.Api.Feature.Auth.Dtos;
using Odorem.Api.Models;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature.Auth
{
    public class LogninService
    {
        private DB_OdoremContext _OdoremContext;
        private readonly IMapper _mapper;

        public LogninService(DB_OdoremContext odoremContext)
        {
            _OdoremContext = odoremContext;
        }

        public Usuarios AuthenticateAccess(string user, string pass)
        {
            var usuario = _OdoremContext.Usuarios.Where(x => x.Usuario == user && x.Contrasena == pass).FirstOrDefault();
            //if (usuario is null)
            return usuario;

            //throw new NotImplementedException();
        }

        public async Task<UsuariosDto> LoginAsync(SignUpDto signUpDto)
        {
            //var result = await _signInManager.PasswordSignInAsync(signUpDto.Usuario, signUpDto.Contraseña, false, false);
            //if (!result.Succeeded)
            //{
            //    return null;
            //}

            var usuario = _OdoremContext.tbUsuarios.FirstOrDefaultAsync(x => x.Usuario == signUpDto.Usuario && x.Apellido == signUpDto.Contraseña);
            UsuariosDto usuarioDto = _mapper.Map<UsuariosDto>(usuario);
            //usuarioDto.Token = await GetTokenAsync(signUpDto.Usuario);

            return usuarioDto;

        }

        //public async Task<string> GetTokenAsync(string Usuario)
        //{
        //    //var result = await _signInManager.PasswordSignInAsync(signUpDto.Usuario, signUpDto.Contraseña, false, false);
        //    //if (!result.Succeeded)
        //    //{
        //    //    return null;
        //    //}

        //    var authClaim = new List<Claim>
        //    {
        //        new     Claim(ClaimTypes.Name, Usuario),
        //        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        //    };

        //    var authSigninKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["JWT:Secret"]));

        //    var token = new JwtSecurityToken(
        //        issuer: _configuration["JWT:ValidUser"],
        //        audience: _configuration["JWT:ValidAudience"],
        //        expires: DateTime.Now.AddDays(1),
        //        claims: authClaim,
        //        signingCredentials: new SigningCredentials(authSigninKey, SecurityAlgorithms.HmacSha256Signature)
        //        );
        //    return new JwtSecurityTokenHandler().WriteToken(token);

        //}

    }
}