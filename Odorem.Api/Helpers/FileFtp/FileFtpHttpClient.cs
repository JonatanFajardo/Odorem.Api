using System.Net;
using System.Net.Http.Headers;

namespace Odorem.Api.Helpers.FileFtp
{
    public class FileFtpHttpClient : IFileFtp
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public string Destiny { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void Upload(IFormFile file)
        {
            var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType);

            content.Add(fileContent, "file", file.FileName);
        }

        public byte[] Download(string nombreImagen, string resquestUri)
        {
            throw new NotImplementedException();
        }

        public async void DownloadFileAsync(string uri, string outputPath)
        {
            WebClient client = new WebClient();
            client.Credentials = new NetworkCredential("username", "password");
            //client.DownloadFile("ftp://ftp.example.com/remote/path/file.zip", @"C:\local\path\file.zip");
        }

        public List<string> ListFiles(string resquestUri)
        {
            throw new NotImplementedException();
        }

        public string Upload(IFormFile File, string ResquestUri)
        {
            throw new NotImplementedException();
        }

        public List<string> ListFiles()
        {
            throw new NotImplementedException();
        }

        public string Upload(string ResquestUri, IFormFile File)
        {
            throw new NotImplementedException();
        }

        string IFileFtp.Upload(IFormFile File)
        {
            throw new NotImplementedException();
        }

        public byte[] Download(string NombreImagen)
        {
            throw new NotImplementedException();
        }
    }
}
