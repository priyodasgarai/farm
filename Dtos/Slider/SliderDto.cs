namespace Farm.Dtos.Slider
{
    public class SliderDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Image { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? Status { get; set; }
    }
}
