using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CoreApiResponse;
using Farm.Interfaces;
using Farm.Dtos.Slider;
using System.Net;

namespace Farm.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class SliderController : BaseController
    {
        public readonly ILogger<SliderController> _logger;
        public readonly ISliderRepository _sliderRepo;
        private readonly IFileService _fileService;
        public SliderController(ILogger<SliderController> logger, ISliderRepository sliderRepo, IFileService fileService)
        {
            _sliderRepo = sliderRepo;
            _logger = logger;
            _fileService = fileService;
        }
        [HttpGet]
        [Route("all-Slider")]
        public async Task<IActionResult> GetSlider()
        {

            try
            {
                var slider = await _sliderRepo.GetAllSliderAsync(null);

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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);
                var Slider = await _sliderRepo.GetSliderByIdAsync(id);
                if (Slider == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                return CustomResult("Data loaded successfully", Slider, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateSliderRequestDto SliderDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);
                string SliderImage = "";
                if (SliderDTO.ImageFile != null)
                {

                    var fileResult = _fileService.SaveImage(SliderDTO.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        SliderImage = fileResult.Item2;
                    }
                }
                var SliderModel = new Models.Slider
                {
                    Name = SliderDTO.Name,

                    Image = SliderImage
                };
                var result = await _sliderRepo.AddSliderAsync(SliderModel);
                if (!result)
                    return CustomResult("Could not save data", HttpStatusCode.BadRequest);
                //  var result = CreatedAtAction(nameof(GetById), new { id = SliderModel.Id }, SliderModel.Sliderdto());
                return CustomResult("Data added successfully", result, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                var Slider = await _sliderRepo.GetSliderByIdAsync(id);
                if (Slider == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                if (Slider.Image != "")
                {
                    _fileService.DeleteImage(Slider.Image);
                }
                var categoryModel = await _sliderRepo.DeleteSliderAsync(id);
                // return Ok(categoryModel);
                if (categoryModel == false)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                return CustomResult("Data delete successfully", HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }
        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateSliderRequestDto SliderRequestDto)
        {
            try
            {

                var Slider = await _sliderRepo.GetSliderByIdAsync(id);
                if (Slider == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                string SliderImage = "";
                if (SliderRequestDto.ImageFile != null)
                {
                    var fileResult = _fileService.SaveImage(SliderRequestDto.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        SliderImage = fileResult.Item2;
                        _fileService.DeleteImage(Slider.Image);
                    }

                }
               // return CustomResult("SliderRequestDto", SliderRequestDto, HttpStatusCode.NotFound);

                var SliderModel = new Models.Slider
                {
                    Id = Slider.Id,
                    Name = (String.IsNullOrEmpty(SliderRequestDto.Name)) ? Slider.Name : SliderRequestDto.Name,
                    Image = SliderImage,
                    Status = (int)SliderRequestDto.Status
                };
                var updatedSlider = await _sliderRepo.UpdateSliderAsync(SliderModel);
                if (updatedSlider == false)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                return CustomResult("Data Updated successfully", updatedSlider, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }

    }
}
