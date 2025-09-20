using Dapper;
using Farm.Dtos.Category;
using Farm.Interfaces;
using Farm.Models;
using Microsoft.Data.SqlClient;
using System.Data;


namespace Farm.Repository
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public CategoryRepository(ISqlDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> AddCategoryAsync(Category category)
        {
            string query = "SaveCategory";
            await _db.SaveData(query , new
            { category.Name, category.Image,category.Description,category.ParentId });
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            string query = "DeleteCategory";
            await _db.SaveData(query, new { Id = id });
            return true;
        }

        public async Task<PaginateCategoryResult> GetCategoryAllAsync(int page, int limit, string? searchTerm, string? sortColumn, string? sortDirection)
        {
            string query = "GetCategories";
            using IDbConnection connection = new SqlConnection(_connectionString);
            using var multi = await connection.QueryMultipleAsync(query , new
            {
                Page = page,
                Limit = limit,
                SearchTerm = searchTerm,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            }, commandType: CommandType.StoredProcedure);

            var TotalList = await multi.ReadAsync<CategoryDto>();
            var TotalData = await multi.ReadFirstAsync<PaginationData>();
            return new PaginateCategoryResult
            {
                List = TotalList,
                CountData = TotalData ?? new PaginationData(0, 0)
            };
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            string query = "GetCategoryById";
            IEnumerable<CategoryDto> result = await _db.GetData<CategoryDto, dynamic>
               (query, new { Id = id });

            return result.FirstOrDefault();
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            string query = "UpdateCategory";
            await _db.SaveData(query, new { category.Id,category.Name,category.Description,category.ParentId,category.Image,category.Status });
            return true;
        }
    }
}
