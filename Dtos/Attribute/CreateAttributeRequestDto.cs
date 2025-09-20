using System.ComponentModel.DataAnnotations;

namespace Farm.Dtos.Attribute
{
    public class CreateAttributeRequestDto
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public string SKU { get; set; }
        [Required]
        public string Unit { get; set; }
        [Required]
        public int Size { get; set; }
        [Required]
        public int StockQuantity { get; set; }
        [Required]
        public decimal? Price { get; set; }
    }
}
