using Farm.Dtos.Brand;
using Farm.Models;

namespace Farm.Interfaces
{
    public interface IBrandRepository
    {
        Task<bool> AddBrandAsync(Brand brand);
        Task<bool> UpdateBrandAsync(Brand brand);
        Task<bool> DeleteBrandAsync(int id);
        Task<BrandDto?> GetBrandByIdAsync(int id);
        Task<PaginateBrandResult> GetBrandAllAsync(int page, int limit, string? searchTerm, string? sortColumn, string? sortDirection);
    }
}
