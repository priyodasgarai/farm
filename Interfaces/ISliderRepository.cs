using Farm.Dtos.Slider;
using Farm.Models;

namespace Farm.Interfaces
{
    public interface ISliderRepository
    {
        Task<bool> AddSliderAsync(Slider slider);
        Task<bool> UpdateSliderAsync(Slider slider);
        Task<bool> DeleteSliderAsync(int id);
        Task<SliderDto?> GetSliderByIdAsync(int id);
        Task<IEnumerable<SliderDto>> GetAllSliderAsync(int? status);
    }
}
