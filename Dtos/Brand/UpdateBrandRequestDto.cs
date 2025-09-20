using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Dtos.Brand
{
    public class UpdateBrandRequestDto
    {
        public string? Name { get; set; } = string.Empty;
        public int? Status { get; set; } = 1;
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
