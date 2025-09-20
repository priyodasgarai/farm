namespace Farm.Dtos.Brand
{
    public class PaginateBrandResult
    {
        public IEnumerable<BrandDto> List { get; set; }
        public PaginationData CountData { get; set; }
    }
    public record PaginationData(int TotalRecords, int TotalPages);
}
