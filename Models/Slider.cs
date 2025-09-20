using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Models
{

    [Table("Slider")]
    public class Slider
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Image { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        [Comment("0=Deactivate,1=Active")]
        public int Status { get; set; } = 1;
      
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
