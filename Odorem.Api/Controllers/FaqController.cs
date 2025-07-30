using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature;

namespace Odorem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FaqController : ControllerBase
    {
        private readonly FaqServices _faqServices;

        public FaqController(FaqServices faqServices)
        {
            _faqServices = faqServices;
        }

        [HttpGet("ObtenerFaq")]
        public async Task<IActionResult> ObtenerFaq()
        {
            var resultadoFaq = await _faqServices.ObtenerFaq();
            return Ok(resultadoFaq);
        }
    }
}
