namespace Odorem.Api.Helpers.FileFtp
{
    public class Helpers
    {
        private static string ConvertFormFileToBase64(IFormFile file)
        {
            using (var memoryStream = new MemoryStream())
            {
                // Read the file contents into a byte array
                file.CopyTo(memoryStream);
                var fileBytes = memoryStream.ToArray();

                // Convert the byte array to a Base64-encoded string
                var base64String = Convert.ToBase64String(fileBytes);

                return base64String;
            }
        }
    }
}
