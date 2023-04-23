 

namespace Odorem.Api.Helpers.FileFtp.Dtos
{
    public class ArchivoModel
    {
         
        public string File64String { get; set; }
        public string Name { get; set; }
        public IFormFile? File { get; set; }
        //public  Tuple<bool, string> UploadFiles()
        //{
        //    foreach (var file in Files)
        //    {

        //        //IFormFile file64 = ConvertBase64StringToIFormFile(file, Names);
        //        string re = _fileFtp.Upload(file64);
        //    }
        //};

        public ArchivoModel()
        {
            if (File64String != null)
            {
                //File = ConvertBase64StringToIFormFile(File64String, Name);
            }
        }

        public IFormFile ConvertBase64StringToIFormFile()
        {
            // Convert the Base64 string to a byte array
            byte[] fileBytes = Convert.FromBase64String(File64String);

            // Create a new MemoryStream and write the byte array to it
            MemoryStream memoryStream = new MemoryStream(fileBytes);

            // Reset the MemoryStream's position to the beginning
            memoryStream.Position = 0;

            // Create a new instance of the FormFile class, passing in the MemoryStream, the file name, and the content type
            File = new FormFile(memoryStream, 0, memoryStream.Length, null, Name);
            return new FormFile(memoryStream, 0, memoryStream.Length, null, Name);
        }
    }
}
