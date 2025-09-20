namespace Farm.Dtos.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; } 
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public string? Thumbnail { get; set; }
        public string? CategoryName { get; set; }
        public string? BrandName { get; set; } 
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
