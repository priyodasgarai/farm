using Dapper;
using Farm.Dtos.Product;
using Farm.Interfaces;
using Farm.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Farm.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public ProductRepository(ISqlDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");

        }
        public  async Task<bool> AddProductAsync(Product product)
        {
            string query = "ProductSave";
            await _db.SaveData(query, new
            { product.BrandId, product.CategoryId, product.Description, product.Name, product.Thumbnail });
            return true;
        }

        public  async Task<bool> DeleteProductAsync(int id)
        {
            string query = "ProductDelete";
            await _db.SaveData(query, new { Id = id });
            return true;
        }

        public  async Task<PaginateProductResult> GetProductAllAsync(int page, int limit, string? searchTerm, string? sortColumn, string? sortDirection)
        {
            string query = "ProductGetALL";
            using IDbConnection connection = new SqlConnection(_connectionString);
            using var multi = await connection.QueryMultipleAsync(query, new
            {
                Page = page,
                Limit = limit,
                SearchTerm = searchTerm,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            }, commandType: CommandType.StoredProcedure);
            var productList = await multi.ReadAsync<ProductDto>();
            var pData = await multi.ReadFirstAsync<PaginationData>();
            return new PaginateProductResult
            {
                List = productList,
                CountData = pData ?? new PaginationData(0, 0)
            };
        }

        public  async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            string query = "ProductGetById";
            IEnumerable<ProductDto> result = await _db.GetData<ProductDto, dynamic>(query, new { Id = id });
            return result.FirstOrDefault();
        }

        public  async Task<bool> UpdateProductAsync(Product product)
        {
            string query = "ProductUpdate";
            await _db.SaveData(query, new { product.Id, product.Description, product.Name, product.CategoryId, product.BrandId, product.Thumbnail, product.Status });
            return true;
        }
    }
}
