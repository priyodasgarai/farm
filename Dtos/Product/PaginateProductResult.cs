namespace Farm.Dtos.Product
{
    public class PaginateProductResult
    {
        public IEnumerable<ProductDto> List { get; set; }
        public PaginationData CountData { get; set; }
    }
    public record PaginationData(int TotalRecords, int TotalPages);
}
