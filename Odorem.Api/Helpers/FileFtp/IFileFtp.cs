namespace Odorem.Api.Helpers.FileFtp
{
    public interface IFileFtp
    {
        public string Destiny { get; set; }

        public List<string> ListFiles();

        public Task<string?> Upload(IFormFile File);

        public Task<string?> DownloadAsync(string NombreImagen);

        public string? Download(string NombreImagen);
    }
}