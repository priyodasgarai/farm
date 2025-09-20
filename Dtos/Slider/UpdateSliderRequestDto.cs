using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Dtos.Slider
{
    public class UpdateSliderRequestDto
    {
        public string? Name { get; set; } = string.Empty;
        public int? Status { get; set; } = 1;
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
