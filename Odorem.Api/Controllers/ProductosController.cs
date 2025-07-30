using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature;
using Odorem.Api.Helpers.FileFtp;
using System.Diagnostics;
using System.Text;

namespace Odorem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ProductosServices _productosServices;
        private readonly IFileFtp _fileFtp;

        public ProductosController(ProductosServices productosServices, IFileFtp fileFtp)
        {
            _productosServices = productosServices;
            _fileFtp = fileFtp;
            _fileFtp.Destiny = "LoggingFTP";
        }

        [HttpGet("ObtenerProductosCards")]
        public async Task<IActionResult> ObtenerProductosCards()
        {
            List<Feature.Dtos.ProductosDto> ObtenerProductos = await _productosServices.ObtenerProductos();

            return Ok(ObtenerProductos);
        }

        [HttpGet("BuscarProducto/{Id}")]
        public async Task<IActionResult> BuscarProducto(int Id)
        {
            var result = await _productosServices.BuscarProducto(Id);
            return Ok(result);
        }

        [HttpGet("ObtenerProductosSimilaresPorFragancia/{Id}/{Cantidad}")]
        public async Task<IActionResult> ObtenerProductosSimilaresPorFragancia(int Id, int Cantidad)
        {
            var result = await _productosServices.ObtenerProductosSimilaresPorFragancia(Id, Cantidad);
            return Ok(result);
        }

        [HttpGet("ObtenerProductosSimilares/{Cantidad}")]
        public async Task<IActionResult> ObtenerProductosSimilares(int Cantidad)
        {
            var result = await _productosServices.ObtenerProductosSimilares(Cantidad);
            return Ok(result);
        }


        [HttpGet("ObtenerProductosNovedades/{Cantidad}")]
        public async Task<IActionResult> ObtenerProductosNovedades(int Cantidad)
        {
            var result = await _productosServices.ObtenerProductosNovedades(Cantidad);
            return Ok(result);
        }

        [HttpPost("subir")]
        public async Task<IActionResult> subir(IFormFile file)
        {
            string url = "files.000webhost.com";

            await _fileFtp.Upload(file);
            return Ok();
        }

        public static async Task<string> ReadAsStringAsync(IFormFile file)
        {
            var result = new StringBuilder();
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                while (reader.Peek() >= 0)
                    result.AppendLine(await reader.ReadLineAsync());
            }
            return result.ToString();
        }

        //public static List<string> ReadAsList(IFormFile file)
        //{
        //    var result = new StringBuilder();
        //    using (var reader = new StreamReader(file.OpenReadStream()))
        //    {
        //        while (reader.Peek() >= 0)
        //            result.AppendLine(reader.ReadLine());
        //    }
        //    return result;
        //}

        [HttpPost("Descargar")]
        public async Task<IActionResult> DescargarAsync(string nombre)
        {
            var result = await _fileFtp.DownloadAsync(nombre);

            return Ok(result);
        }

        private async void medir(string nombre)
        {
            // Crear un objeto Stopwatch
            Stopwatch stopwatch = new Stopwatch();

            // Iniciar el temporizador
            stopwatch.Start();

            // Llamar al método que queremos medir

            // Detener el temporizador
            stopwatch.Stop();

            // Mostrar el tiempo transcurrido
            Console.WriteLine("Tiempo transcurrido: {0}", stopwatch.Elapsed);
        }

        [HttpPost("GetFiles")]
        public List<string> GetFiles()
        {
            var result = _fileFtp.ListFiles();
            return result;
        }

        [HttpGet("ObtenerMedidas")]
        public async Task<IActionResult> ObtenerMedidas()
        {
            var resultado = _productosServices.ObtenerMedidas();
            return Ok(resultado);
        }

        public static async Task<string> ReadFormFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return await Task.FromResult((string)null);
            }

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                return await reader.ReadToEndAsync();
            }
        }
    }
}