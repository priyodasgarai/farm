using Farm.Dtos.Attribute;
using Farm.Dtos.Brand;
using Farm.Dtos.ListData;
using Farm.Interfaces;
using Farm.Models;

namespace Farm.Repository
{
    public class AttributeRepository : IAttributeRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public AttributeRepository(ISqlDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }
        public  async  Task<bool> AddAttributeAsync(Models.Attribute attribute)
        {
            string query = "AttributeSave";
            await _db.SaveData(query, new { attribute.ProductId, attribute.SKU, attribute.Unit, attribute.Size, attribute.StockQuantity, attribute.Price });
            return true;
        }

        public  async  Task<bool> DeleteAttributeAsync(int id)
        {
            string query = "AttributeDelete";
            await _db.SaveData(query, new { Id = id });
            return true;
        }

        public  async  Task<AttributeDto?> GetAttributeByIdAsync(int id)
        {
            string query = "AttributeGetById";
            IEnumerable<AttributeDto> result = await _db.GetData<AttributeDto, dynamic>(query, new { Id = id });
            return result.FirstOrDefault();
        }

        public  async  Task<IEnumerable<AttributeDto>> GetAttributeByProduct(int ProductId)
        {
            string query = "AttributeGetByProductId";
            return await _db.GetData<AttributeDto, dynamic>(query, new { ProductId = ProductId });
        }

        public  async  Task<bool> UpdateAttributeAsync(Models.Attribute attribute)
        {
            string query = "AttributeUpdateAsDefault";
            await _db.SaveData(query, new { attribute.Id, attribute.ProductId });
            return true;
        }

        public  async  Task<bool> UpdateIsDefaultAttributeAsync(Models.Attribute attribute)
        {
            string query = "AttributeUpdateAll";
            await _db.SaveData(query, new { attribute.SKU, attribute.Unit, attribute.Size, attribute.StockQuantity, attribute.Price,attribute.Id, attribute.Status });
            return true;
        }
    }
}
