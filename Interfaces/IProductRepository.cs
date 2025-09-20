using Farm.Dtos.Product;
using Farm.Models;

namespace Farm.Interfaces
{
    public interface IProductRepository
    {
        Task<bool> AddProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<PaginateProductResult> GetProductAllAsync(int page, int limit, string? searchTerm, string? sortColumn, string? sortDirection);
    }
}
