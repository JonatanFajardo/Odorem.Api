using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature;

namespace Odorem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly MarcasService _marcasService;

        public MarcaController(MarcasService marcasService)
        {
            _marcasService = marcasService;
        }

        [HttpGet("ObtenerMarcas")]
        public async Task<IActionResult> ObtenerMarcas()
        {

            var result = await _marcasService.ObtenerMarcasAsync();
            return Ok(result);
        }
    }
}
