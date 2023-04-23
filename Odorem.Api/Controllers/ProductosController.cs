using Microsoft.AspNetCore.Mvc;
using Odorem.Api.Feature;
using Odorem.Api.Helpers.FileFtp;
using Odorem.Api.Models;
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
        public async Task<IActionResult> ObtenerProductosCardsAsync()
        {
            List<Feature.Dtos.ProductosDto> ObtenerProductos = _productosServices.ObtenerProductos();

            int pageSize = 200;
            int startIndex = 0;

            //var paginaElementos = ObtenerProductos.Skip(startIndex).Take(pageSize);
            //foreach (var item in ObtenerProductos)
            //{
            //        string s = await _fileFtp.DownloadAsync(item.prod_LinkDocumento);
            //    item.prod_Documento = s;
            //}

            return Ok(ObtenerProductos);
        }









        //[HttpPost]
        //[Route("FTPUpload")]
        //public async Task<IActionResult> FTPUpload([FromForm] FileUploadVM fileUploadVM)
        //{
        //    //FileNameCustom
        //    try
        //    {
        //        string uploadUrl = String.Format("ftp://files.000webhost.com/public_html/" + fileUploadVM.File.FileName);
        //        var request = (FtpWebRequest)WebRequest.Create(uploadUrl);
        //        //request.EnableSsl = true;
        //        request.Method = WebRequestMethods.Ftp.UploadFile;
        //        request.Credentials = new NetworkCredential("odorem", "CAMBIAR_PASSWORD");

        //        var stream = fileUploadVM.File.OpenReadStream();
        //        byte[] buffer = new byte[1024];
        //        byte[] fileContents;
        //        using (var ms = new MemoryStream())
        //        {
        //            int read;
        //            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        //            {
        //                ms.Write(buffer, 0, read);
        //            }
        //            fileContents = ms.ToArray();
        //        }
        //        using (Stream requestStream = request.GetRequestStream())
        //        {
        //            requestStream.Write(fileContents, 0, fileContents.Length);
        //        }
        //        FtpWebResponse response = (FtpWebResponse)request.GetResponse();
        //        Console.WriteLine("Upload File Complete, status {0}", response.StatusDescription);
        //        return Ok("Upload Successfuly.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest("Upload Failed: " + ex.Message);
        //    }
        //}

        [HttpPost("subir")]
        public async Task<IActionResult> subir(IFormFile file)
        {
            //La variable "file" recibe el archivo en el objeto Request.Form
            //Del POST que realiza la aplicacion a este servicio.
            //Se envia un formulario completo donde uno de los valores es el archivo

            //var file = Request.Form.Files[0];

            string url = "files.000webhost.com";
            //using (WebClient client = new WebClient())
            //{
            //    client.Credentials = new NetworkCredential("odorem", "CAMBIAR_PASSWORD");
            //    var s = client.OpenWrite(url);
            //    using (var ftpStream = s)
            //    {
            //        file.CopyTo(ftpStream);
            //    }
            //}

            //List<string> files = new List<string>();
            ////Create FTP request
            //FtpWebRequest request = (FtpWebRequest)FtpWebRequest.Create("files.000webhost.com");

            //request.Method = WebRequestMethods.Ftp.ListDirectory;
            //request.Credentials = new NetworkCredential("odorem", "CAMBIAR_PASSWORD");
            //request.UsePassive = true;
            //request.UseBinary = true;
            //request.KeepAlive = false;

            //FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            //Stream responseStream = response.GetResponseStream();
            //StreamReader reader = new StreamReader(responseStream);

            //while (!reader.EndOfStream)
            //{
            //    files.Add(await reader.ReadLineAsync());
            //}
            //reader.Close();
            //responseStream.Close();
            //response.Close();
            //return Ok();

            //// Get the object used to communicate with the server.
            //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            //request.Method = WebRequestMethods.Ftp.UploadFile;

            //// This example assumes the FTP site uses anonymous logon.
            //request.Credentials = new NetworkCredential("odorem", "CAMBIAR_PASSWORD");

            //// Copy the contents of the file to the request stream.
            //using (FileStream fileStream = File.Open("testfile.txt", FileMode.Open, FileAccess.Read))
            //{
            //    using (Stream requestStream = request.GetRequestStream())
            //    {
            //        await fileStream.CopyToAsync(requestStream);
            //        using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            //        {
            //            Console.WriteLine($"Upload File Complete, status {response.StatusDescription}");
            //        }
            //    }
            //}

            //string url = "ftp://ftp.example.com/remote/path/file.zip";
            //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            //request.Credentials = new NetworkCredential("odorem", "CAMBIAR_PASSWORD");
            //request.Method = WebRequestMethods.Ftp.UploadFile;

            //using (Stream ftpStream = request.GetRequestStream())
            //{
            //    file.CopyTo(ftpStream);
            //}
            //string sl = await ReadFormFileAsync(file);


            ////byte[] buffer = new byte[1024];

            ////var stream = file.OpenReadStream();
            ////byte[] fileContents;
            ////using (var ms = new MemoryStream())
            ////{
            ////    int read;
            ////    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            ////    {
            ////        ms.Write(buffer, 0, read);
            ////    }
            ////    fileContents = ms.ToArray();
            ////}
          await  _fileFtp.Upload(file);
            //_fileFtp.Upload(fileContents.ToString(), file.FileName, "https://files.000webhost.com/public_html/");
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
            //try
            //{
            //    FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://files.000webhost.com/public_html");
            //    request.Method = WebRequestMethods.Ftp.ListDirectory;
            //    request.Credentials = new NetworkCredential("odorem", "CAMBIAR_PASSWORD");
            //    //request.Proxy = null;
            //    //request.EnableSsl = true;

            //    //request.UseBinary = false;
            //    //request.UsePassive = true;

            //    FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            //    Stream responseStream = response.GetResponseStream();
            //    StreamReader reader = new StreamReader(responseStream);
            //    string names = reader.ReadToEnd();

            //    reader.Close();
            //    response.Close();

            //    return names.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            //}
            //catch (Exception e)
            //{
            //    throw;
            //}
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
