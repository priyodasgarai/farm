using CoreApiResponse;
using Farm.Dtos.Brand;
using Farm.Dtos.Category;
using Farm.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Farm.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : BaseController

    {
        private readonly ILogger<BrandController> _logger;
        private readonly IFileService _fileService;
        private readonly IBrandRepository _brandRepository;
        public BrandController(ILogger<BrandController> logger, IFileService fileService, IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
            _logger = logger;
            _fileService = fileService;
        }
        [HttpGet]
        [Route("all-brands")]
        public async Task<IActionResult> GetPaginateBrands(string? searchTerm, string? sortColumn, string? sortDirection, int page = 1, int limit = 10)
        {
            try
            {
                var Brands = await _brandRepository.GetBrandAllAsync(page, limit, searchTerm, sortColumn, sortDirection);
                //   return CustomResult("Data loaded successfully", Brands, HttpStatusCode.OK);
                if (Brands.CountData.TotalRecords > 0)
                {
                    return CustomResult("Data loaded successfully", Brands, HttpStatusCode.OK);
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
                var Brand = await _brandRepository.GetBrandByIdAsync(id);
                if (Brand == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                return CustomResult("Data loaded successfully", Brand, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateBrandRequestDto brandDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);
                string brandImage = "";
                if (brandDTO.ImageFile != null)
                {

                    var fileResult = _fileService.SaveImage(brandDTO.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        brandImage = fileResult.Item2;
                    }
                }
                var brandModel = new Models.Brand
                {
                    Name = brandDTO.Name,

                    Image = brandImage
                };
                var result = await _brandRepository.AddBrandAsync(brandModel);
                if (!result)
                    return CustomResult("Could not save data", HttpStatusCode.BadRequest);
                //  var result = CreatedAtAction(nameof(GetById), new { id = brandModel.Id }, brandModel.branddto());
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
                var brand = await _brandRepository.GetBrandByIdAsync(id);
                if (brand == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                if (brand.Image != "")
                {
                    _fileService.DeleteImage(brand.Image);
                }
                var categoryModel = await _brandRepository.DeleteBrandAsync(id);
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
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateBrandRequestDto brandRequestDto)
        {
            try
            {

                var brand = await _brandRepository.GetBrandByIdAsync(id);
                if (brand == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                string BrandImage = "";
                if (brandRequestDto.ImageFile != null)
                {
                    var fileResult = _fileService.SaveImage(brandRequestDto.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        BrandImage = fileResult.Item2;
                        _fileService.DeleteImage(brand.Image);
                    }

                }
                return CustomResult("brandRequestDto", brandRequestDto, HttpStatusCode.NotFound);

                var brandModel = new Models.Brand
                {
                    Id = brand.Id,
                    Name = (String.IsNullOrEmpty(brandRequestDto.Name)) ? brand.Name : brandRequestDto.Name,
                    Image = BrandImage,
                    Status = (int)brandRequestDto.Status
                };
                var updatedBrand = await _brandRepository.UpdateBrandAsync(brandModel);
                if (updatedBrand == false)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                return CustomResult("Data Updated successfully", updatedBrand, HttpStatusCode.OK);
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
