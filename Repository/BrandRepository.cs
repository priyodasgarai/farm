using Dapper;
using Farm.Dtos.Brand;
using Farm.Interfaces;
using Farm.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Farm.Repository
{
    public class BrandRepository : IBrandRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public BrandRepository(ISqlDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<bool> AddBrandAsync(Brand brand)
        {
            string query = "SaveBrand";
            await _db.SaveData(query, new { brand.Name, brand.Image });
            return true;
        }

        public async Task<bool> DeleteBrandAsync(int id)
        {
            string query = "DeleteBrand";
            await _db.SaveData(query, new { Id = id });
            return true;
        }

        public async Task<PaginateBrandResult> GetBrandAllAsync(int page, int limit, string? searchTerm, string? sortColumn, string? sortDirection)
        {
            string query = "GetBrand";
            using IDbConnection connection = new SqlConnection(_connectionString);
            using var multi = await connection.QueryMultipleAsync(query, new
            {
                Page = page,
                Limit = limit,
                SearchTerm = searchTerm,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            }, commandType: CommandType.StoredProcedure);
            var BrandList = await multi.ReadAsync<BrandDto>();
            var pData = await multi.ReadFirstAsync<PaginationData>();
            return new PaginateBrandResult
            {
                List = BrandList,
                CountData = pData ?? new PaginationData(0, 0)
            };
        }

        public async Task<BrandDto?> GetBrandByIdAsync(int id)
        {
            string query = "GetBrandById";
            IEnumerable<BrandDto> result =await _db.GetData<BrandDto, dynamic>(query, new {Id = id});
            return result.FirstOrDefault();
        }

        public async Task<bool> UpdateBrandAsync(Brand brand)
        {
            string query = "UpdateBrand";
            await _db.SaveData(query, new { brand.Id,brand.Name,brand.Image , brand.Status });
            return true;
        }
    }
}