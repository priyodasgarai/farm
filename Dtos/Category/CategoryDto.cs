namespace Farm.Dtos.Category
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? ParentId { get; set; }
        public string Image { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public int? Status { get; set; }
    }
}
