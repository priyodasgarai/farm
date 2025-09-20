using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Dtos.Category
{
    public class UpdateCategoryRequestDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? ParentId { get; set; } = 0;
        public int? Status { get; set; } = 1;
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

    }
}
