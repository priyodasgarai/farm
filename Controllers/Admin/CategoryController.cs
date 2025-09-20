using CoreApiResponse;
using Farm.Dtos.Category;
using Farm.Interfaces;
using Farm.Models;
using Farm.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Farm.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : BaseController
    {
        private readonly ICategoryRepository _catRepo;
        private readonly ILogger<CategoryController> _logger;
        private readonly IFileService _fileService;
        public CategoryController(ICategoryRepository catRepo,ILogger<CategoryController> logger,IFileService fileService )
        {
            _catRepo = catRepo;
            _logger = logger;
            _fileService = fileService;
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);
                var Category = await _catRepo.GetCategoryByIdAsync(id);
                if (Category == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                return CustomResult("Data loaded successfully", Category, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }
        [HttpGet]
        [Route("all-categories")]
        public async Task<IActionResult> GetPaginateCategories(string? searchTerm, string? sortColumn, string? sortDirection, int page = 1, int limit = 10)
        {
            try
            {
                var Category = await _catRepo.GetCategoryAllAsync(page, limit, searchTerm, sortColumn, sortDirection);
                if (Category.CountData.TotalRecords > 0)
                {
                    return CustomResult("Data loaded successfully", Category, HttpStatusCode.OK);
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

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                var category = await _catRepo.GetCategoryByIdAsync(id);
                if (category == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                if (category.Image != "")
                {
                    _fileService.DeleteImage(category.Image);
                }
                var categoryModel = await _catRepo.DeleteCategoryAsync(id);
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
        [HttpPost()]
        public async Task<IActionResult> Create([FromForm] CreateCtegoryRequestDto categoryDto)
        {

            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);
                string CategoryImage = "";
                if (categoryDto.ImageFile != null)
                {
                    var fileResult = _fileService.SaveImage(categoryDto.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        CategoryImage = fileResult.Item2;
                    }
                }
                var catModel = new Models.Category
                {
                    Name = categoryDto.Name,
                    Description = categoryDto.Description,
                    ParentId = categoryDto.ParentId,                   
                    Image = CategoryImage,
                };
                await _catRepo.AddCategoryAsync(catModel);
                var result = CreatedAtAction(nameof(GetById), new { id = catModel.Id }, catModel);
                return CustomResult("Data added successfully", result, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateCategoryRequestDto categoryUpdateDto)
        {
            try
            {

                var category = await _catRepo.GetCategoryByIdAsync(id);          
                if (category == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
              
                string CategoryImage = "";
                if (categoryUpdateDto.ImageFile != null)
                {
                    var fileResult = _fileService.SaveImage(categoryUpdateDto.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        CategoryImage = fileResult.Item2;
                        _fileService.DeleteImage(category.Image);
                    }

                }             
                var catModel = new Models.Category
                {
                    Id = category.Id,
                    Name = (String.IsNullOrEmpty(categoryUpdateDto.Name)) ? category.Name : categoryUpdateDto.Name,
                    Description = (String.IsNullOrEmpty(categoryUpdateDto.Description)) ? category.Description : categoryUpdateDto.Description,
                    ParentId =  categoryUpdateDto.ParentId,
                    Image = CategoryImage,
                    Status = categoryUpdateDto.Status
                };
                var categoryModel = await _catRepo.UpdateCategoryAsync(catModel);
                if (categoryModel == false)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                return CustomResult("Data Updated successfully", categoryModel, HttpStatusCode.OK);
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
