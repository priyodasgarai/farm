using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Dtos.ListData
{
    [NotMapped]
    public class ProductList
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public string Thumbnail { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public int? Status { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
       
       
    }
}
