using System.ComponentModel.DataAnnotations;

namespace Odorem.Api.Controllers
{
    public class FileUploadVM
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
