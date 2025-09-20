namespace Farm.Dtos.Brand
{
    public class BrandDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Image { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? Status { get; set; }
    }
}
