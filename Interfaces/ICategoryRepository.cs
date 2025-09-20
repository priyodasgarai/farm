using Farm.Dtos.Category;
using Farm.Models;

namespace Farm.Interfaces
{
    public interface ICategoryRepository
    {
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<bool> AddCategoryAsync(Category category);
        Task<bool> UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(int id);      
        Task<PaginateCategoryResult> GetCategoryAllAsync(int page, int limit, string? searchTerm, string? sortColumn, string? sortDirection);
    }
}
