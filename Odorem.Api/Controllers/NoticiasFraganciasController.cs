using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature;

namespace Odorem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoticiasFraganciasController : ControllerBase
    {
        private readonly NoticiasFraganciasServices _noticiasFraganciasServices;

        public NoticiasFraganciasController(NoticiasFraganciasServices noticiasFraganciasServices)
        {
            _noticiasFraganciasServices = noticiasFraganciasServices;
        }

        [HttpGet("ObtenerNoticiasFragancias")]
        public async Task<IActionResult> ObtenerNoticiasFragancias()
        {
            var resultado = _noticiasFraganciasServices.ObtenerNoticiasFragancias();
            return Ok(resultado);
        }

        [HttpGet("ObtenerNoticiasFraganciasHome")]
        public async Task<IActionResult> ObtenerNoticiasFraganciasHome()
        {
            var resultado = _noticiasFraganciasServices.ObtenerNoticiasFraganciasHome();
            return Ok(resultado);
        }
    }
}
