using Farm.Dtos.Attribute;
using Farm.Dtos.Slider;
using Farm.Interfaces;
using Farm.Models;

namespace Farm.Repository
{
    public class SliderRepository : ISliderRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public SliderRepository(ISqlDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }
        public async  Task<bool> AddSliderAsync(Slider slider)
        {
            string query = "SliderSave";
            await _db.SaveData(query, new { slider.Name, slider.Image });
            return true;
        }

        public async  Task<bool> DeleteSliderAsync(int id)
        {
            string query = "SliderDelete";
            await _db.SaveData(query, new { Id = id });
            return true;
        }

        public async  Task<IEnumerable<SliderDto>> GetAllSliderAsync(int? status)
        {
            string query = "SliderGetAll";
            return await _db.GetData<SliderDto, dynamic>(query, new { status = status });
        }

        public async  Task<SliderDto?> GetSliderByIdAsync(int id)
        {
            string query = "SliderGetById";
            IEnumerable<SliderDto> result = await _db.GetData<SliderDto, dynamic>(query, new { Id = id });
            return result.FirstOrDefault();
        }

        public async  Task<bool> UpdateSliderAsync(Slider slider)
        {
            string query = "SliderUpdate";
            await _db.SaveData(query, new { slider.Id, slider.Name, slider.Image, slider.Status });
            return true;
        }
    }
}
