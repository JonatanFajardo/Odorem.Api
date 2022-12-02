using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Odorem;

namespace Odorem.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductosController : ControllerBase
    {
        private DB_OdoremContext _context;

        public ProductosController(DB_OdoremContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            List<Models.tbProductos>? resul = _context.tbProductos.ToList();
            return Ok(resul);
        }


    }
}
