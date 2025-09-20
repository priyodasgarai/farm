using System.ComponentModel.DataAnnotations;

namespace Farm.Dtos.Product
{
    public class CreateProductRequestDto
    {
        [Required]
        [MinLength(3)]
        public string Name { get; set; }
        [Required]
        [MinLength(6)]
        public string Description { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int BrandId { get; set; }    

        [Required]
        public IFormFile? ImageFile { get; set; }
    }
}
