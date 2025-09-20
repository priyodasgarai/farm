
using Farm.Dtos.Attribute;
using Farm.Models;

namespace Farm.Interfaces
{
    public interface IAttributeRepository
    {
        Task<bool> AddAttributeAsync(Models.Attribute attribute);
        Task<bool> UpdateAttributeAsync(Models.Attribute attribute);
        Task<bool> UpdateIsDefaultAttributeAsync(Models.Attribute attribute);
        Task<bool> DeleteAttributeAsync(int id);
        Task<AttributeDto?> GetAttributeByIdAsync(int id);
        Task<IEnumerable<AttributeDto>> GetAttributeByProduct(int ProductId);
    }
}
