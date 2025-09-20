using System.ComponentModel.DataAnnotations;

namespace Farm.Dtos.Category
{
    public class CreateCtegoryRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
      
        [Required]
        public int? ParentId { get; set; }
       
        [Required]       
        public IFormFile? ImageFile { get; set; }

    }
}
