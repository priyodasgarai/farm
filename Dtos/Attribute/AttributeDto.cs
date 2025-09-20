using Microsoft.EntityFrameworkCore;

namespace Farm.Dtos.Attribute
{
    public class AttributeDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string SKU { get; set; }
        public string Unit { get; set; }
        public int Size { get; set; }
        public int StockQuantity { get; set; }
        public decimal? Price { get; set; }
        public bool IsDefault { get; set; }       
        public int Status { get; set; } = 1;
        public DateTime CreatedOn { get; set; }
    }
}
