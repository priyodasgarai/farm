namespace Farm.Dtos.Product
{
    public class UpdateProductRequestDto
    {
        public string? Name { get; set; } 

        public string? Description { get; set; }
        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        public int? Status { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
