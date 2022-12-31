namespace Odorem.Api.Helpers.FileFtp
{
    public interface IFileFtp
    {
        public string Destiny { get; set; }
        public List<string> ListFiles();
        public string Upload(IFormFile File);
        public byte[] Download(string NombreImagen);
    }
}
