using System.ComponentModel.DataAnnotations.Schema;

namespace Farm.Dtos.ListData
{
    [NotMapped]
    public class ProductAttributeList
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;     
        public string Thumbnail { get; set; } = string.Empty;
        public int AttributeId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Size { get; set; }
        public int StockQuantity { get; set; }
        public decimal? Price { get; set; }
        public paginationData? paginationData { get; set; } 
    }
    public record paginationData(int TotalRecords,int TotalPages);
}
