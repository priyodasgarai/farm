using CoreApiResponse;
using Farm.Interfaces;
using Farm.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Farm.Controllers.Web
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : BaseController
    {
        public readonly ILogger<HomeController> _logger;
        public readonly ISliderRepository _sliderRepo;
        public HomeController(ILogger<HomeController> logger,ISliderRepository sliderRepo)
        {
            _sliderRepo=sliderRepo;
            _logger = logger;
        }
        [HttpGet]
        [Route("all-Slider")]
        public async Task<IActionResult> GetSlider(int status = 1)
        {
            
            try
            {
                var slider = await _sliderRepo.GetAllSliderAsync(status);

                if (slider.Count() > 0)
                {
                    return CustomResult("Data loaded successfully", slider, HttpStatusCode.OK);
                }
                else
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }

        }
    }
}
