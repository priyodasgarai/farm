using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Models
{
    [Table("ProductImages")]
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Image { get; set; } = string.Empty;
        [Comment("0=Deactivate,1=Active")]
        public int Status { get; set; } = 1;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public Product? Product { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
