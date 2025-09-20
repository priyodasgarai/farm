using CoreApiResponse;
using Farm.Dtos.Product;
using Farm.Interfaces;
using Farm.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Farm.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductController> _logger;
        private readonly IFileService _fileService;
        private readonly IBrandRepository _brandRepository;
        private readonly ICategoryRepository _categoryRepository;
        public ProductController(IProductRepository productRepository
            ,ILogger<ProductController> logger
            ,IFileService fileService
            ,ICategoryRepository categoryRepository
            ,IBrandRepository brandRepository
            
            
            )
        {
            _logger = logger;
            _fileService = fileService;
            _productRepository = productRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
        }
        [HttpGet]
        [Route("all-products")]
        public async Task<IActionResult> GetAllProduct(string? searchTerm, string? sortColumn, string? sortDirection, int page = 1, int limit = 10)
        {
            try
            {
                var product = await _productRepository.GetProductAllAsync(page, limit, searchTerm, sortColumn, sortDirection);
                //   return CustomResult("Data loaded successfully", product, HttpStatusCode.OK);
                if (product.CountData.TotalRecords > 0)
                {
                    return CustomResult("Data loaded successfully", product, HttpStatusCode.OK);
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
                var Product = await _productRepository.GetProductByIdAsync(id);
                if (Product == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                return CustomResult("Data loaded successfully", Product, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateProductRequestDto productDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);

                var Category = await _categoryRepository.GetCategoryByIdAsync(productDTO.CategoryId);
                if (Category == null)
                {
                    return CustomResult("Category does not exist", HttpStatusCode.BadRequest);
                }
                var Brand = await _brandRepository.GetBrandByIdAsync(productDTO.BrandId);
                if (Brand == null)
                {
                    return CustomResult("Brand does not exist",HttpStatusCode.BadRequest);
                }
                string ProductImage = "";
                if (productDTO.ImageFile != null)
                {

                    var fileResult = _fileService.SaveImage(productDTO.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        ProductImage = fileResult.Item2;
                    }
                }
                var ProductModel = new Models.Product
                {
                    Name = productDTO.Name,
                    Description=productDTO.Description,
                    CategoryId = productDTO.CategoryId,
                    BrandId = productDTO.BrandId,
                    Thumbnail = ProductImage
                };
                var result = await _productRepository.AddProductAsync(ProductModel);
                if (!result)
                    return CustomResult("Could not save data", HttpStatusCode.BadRequest);
                //  var result = CreatedAtAction(nameof(GetById), new { id = ProductModel.Id }, ProductModel.productDTO());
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
                var Product = await _productRepository.GetProductByIdAsync(id);
                if (Product == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                if (Product.Thumbnail != "")
                {
                    _fileService.DeleteImage(Product.Thumbnail);
                }
                var categoryModel = await _productRepository.DeleteProductAsync(id);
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
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateProductRequestDto ProductRequestDto)
        {
            try
            {

                var Product = await _productRepository.GetProductByIdAsync(id);
                if (Product == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }               
                var Category = await _categoryRepository.GetCategoryByIdAsync(ProductRequestDto.CategoryId);
                if (Category == null)
                {
                    return CustomResult("Category does not exist", HttpStatusCode.BadRequest);
                }
                var Brand = await _brandRepository.GetBrandByIdAsync(ProductRequestDto.BrandId);
                if (Brand == null)
                {
                    return CustomResult("Brand does not exist", HttpStatusCode.BadRequest);
                }

                string ProductImage = "";
                if (ProductRequestDto.ImageFile != null)
                {
                    var fileResult = _fileService.SaveImage(ProductRequestDto.ImageFile);
                    if (fileResult.Item1 == 1)
                    {
                        ProductImage = fileResult.Item2;
                        _fileService.DeleteImage(Product.Thumbnail);
                    }

                }
                var ProductModel = new Models.Product
                {
                    Id = Product.Id,                   
                    Description = (String.IsNullOrEmpty(ProductRequestDto.Description)) ? Product.Description : ProductRequestDto.Description,
                    CategoryId = ProductRequestDto.CategoryId,
                    BrandId = ProductRequestDto.BrandId,
                    Name = (String.IsNullOrEmpty(ProductRequestDto.Name)) ? Product.Name : ProductRequestDto.Name,
                    Thumbnail = ProductImage,
                    Status = (int)ProductRequestDto.Status
                };
                var updatedProduct = await _productRepository.UpdateProductAsync(ProductModel);
                if (updatedProduct == false)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                return CustomResult("Data Updated successfully", updatedProduct, HttpStatusCode.OK);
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
