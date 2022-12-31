using System.Net;

namespace Odorem.Api.Helpers.FileFtp
{
    public class FileFtpWebRequest : IFileFtp
    {
        public IConfiguration _Configuration { get; }
        public string Destiny { get; set; }
        public FileFtpWebRequest(IConfiguration configuration)
        {
            _Configuration = configuration;
        }

        public List<string>? ListFiles()
        {
            try
            {
                //string downloadUri = _Configuration[$"LoggingFTP:algo"];
                //var title = _Configuration.GetSection("LoggingFTP:algo").Value;

                FtpWebRequest request = CreateFtpWebRequest(WebRequestMethods.Ftp.ListDirectory);
                //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_Configuration[$"LoggingFTP:{resquestUri}"]);
                //request.Method = WebRequestMethods.Ftp.ListDirectory;
                //request.Credentials = new NetworkCredential(_Configuration["LoggingFTP:User"], _Configuration["LoggingFTP:Password"]);
                //request.Proxy = null;
                //request.EnableSsl = true;

                //request.UseBinary = false;
                //request.UsePassive = true;

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Stream responseStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(responseStream);
                string names = reader.ReadToEnd();

                reader.Close();
                response.Close();

                return names.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //throw e;
                return default(List<string>);
            }
        }

        public string? Upload(IFormFile File)
        {

            try
            {
                string uploadUrl = $"{File.FileName}";
                //string uploadUrl = $"{_Configuration[$"LoggingFTP:{ResquestUri}"]}/{File.FileName}";
                //var request = (FtpWebRequest)WebRequest.Create(uploadUrl);
                ////request.EnableSsl = true;
                //request.Method = WebRequestMethods.Ftp.UploadFile;
                //request.Credentials = new NetworkCredential(_Configuration["LoggingFTP:User"], _Configuration["LoggingFTP:Password"]);

                FtpWebRequest request = CreateFtpWebRequest(WebRequestMethods.Ftp.UploadFile, uploadUrl);


                var stream = File.OpenReadStream();
                byte[] buffer = new byte[1024];
                byte[] fileContents;
                using (var ms = new MemoryStream())
                {
                    int read;
                    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ms.Write(buffer, 0, read);
                    }
                    fileContents = ms.ToArray();
                }
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileContents, 0, fileContents.Length);
                }
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Console.WriteLine("Upload File Complete, status {0}", response.StatusDescription);
                return response.StatusDescription;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public byte[]? Download(string NombreImagen)
        {
            try
            {
                string downloadUri = $"{NombreImagen}";
                //string downloadUri = $"{_Configuration[$"LoggingFTP:{ResquestUri}"]}/{NombreImagen}";
                //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(downloadUri);
                //request.Method = WebRequestMethods.Ftp.DownloadFile;
                //request.Credentials = new NetworkCredential(_Configuration["LoggingFTP:User"], _Configuration["LoggingFTP:Password"]);
                FtpWebRequest request = CreateFtpWebRequest(WebRequestMethods.Ftp.DownloadFile, downloadUri);

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                byte[]? bytes = default(byte[]);
                using (var memstream = new MemoryStream())
                {
                    Stream responseStream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(responseStream);
                    reader.BaseStream.CopyTo(memstream);
                    bytes = memstream.ToArray();
                    reader.Close();
                    response.Close();
                }
                string base64 = $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
                //base64 = + base64;        
                return bytes;
            }
            catch (WebException)
            {
                return null;
            }
        }

        private FtpWebRequest CreateFtpWebRequest(string method, string path = null)
        {
            string Uri;

            if (string.IsNullOrEmpty(path))
                Uri = _Configuration[$"{Destiny}:Path"];
            else
                Uri = _Configuration[$"{Destiny}:Path"] + "/" + path;

            var req = (FtpWebRequest)WebRequest.Create(Uri);
            req.Method = method;
            //req.Method = method;
            req.Credentials = new NetworkCredential(_Configuration[$"{Destiny}:User"], _Configuration[$"{Destiny}:Password"]);


            return req;
        }

        //public void Upload(IFormFile File)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
