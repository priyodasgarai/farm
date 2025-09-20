using System.ComponentModel.DataAnnotations;

namespace Farm.Dtos.Slider
{
    public class CreateSliderRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public IFormFile? ImageFile { get; set; }
    }
}
