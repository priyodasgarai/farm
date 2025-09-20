
namespace Farm.Dtos.Category
{
    public class PaginateCategoryResult
    {
      
            public IEnumerable<CategoryDto> List { get; set; }
            public PaginationData CountData { get; set; }
        
       
    }
    public record PaginationData(int TotalRecords, int TotalPages);
}
