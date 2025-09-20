using System.ComponentModel.DataAnnotations;

namespace Farm.Dtos.Brand
{
    public class CreateBrandRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public IFormFile? ImageFile { get; set; }
    }
}
