using CoreApiResponse;
using Farm.Dtos.Attribute;
using Farm.Dtos.Slider;
using Farm.Interfaces;
using Farm.Models;
using Farm.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Farm.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttributeController : BaseController
    {
        private readonly ILogger<AttributeController> _logger;
        private readonly IAttributeRepository _attributeRepository;
        private readonly IProductRepository _productRepository;
        public AttributeController(ILogger<AttributeController> logger, IAttributeRepository attributeRepository, IProductRepository productRepository)
        {
            _productRepository = productRepository;
            _attributeRepository = attributeRepository;
            _logger = logger;
        }
        [HttpGet()]
        [Route("attribute=by-product-{ProductId:int}")]
        public async Task<IActionResult> GetByProductId([FromRoute] int ProductId) {

            try
            {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);
                var attribut = await _attributeRepository.GetAttributeByProduct(ProductId);
                if (attribut.Count() > 0) {
                    return CustomResult("Data loaded successfully", attribut, HttpStatusCode.OK);
                }
                return CustomResult("Data not found", HttpStatusCode.NotFound);

            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogError(ex.Message);
                return CustomResult(ex.Message, HttpStatusCode.BadRequest);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateAttributeRequestDto requestDto)
        {
            try {
                if (!ModelState.IsValid)
                    return CustomResult("One or more validation errors occurred", ModelState, HttpStatusCode.BadRequest);

                var Product = await _productRepository.GetProductByIdAsync(requestDto.ProductId);
                if (Product == null)
                {
                    return CustomResult("Product not found", HttpStatusCode.NotFound);
                }
                var attributModel = new Models.Attribute
                {
                    ProductId = requestDto.ProductId,
                    SKU = requestDto.SKU,
                    Unit = requestDto.Unit,
                    Size = requestDto.Size,
                    Price = requestDto.Price,
                    StockQuantity = requestDto.StockQuantity

                };
                var result = await _attributeRepository.AddAttributeAsync(attributModel);
                if (!result)
                    return CustomResult("Could not save data", HttpStatusCode.BadRequest);

                return CustomResult("Data added successfully", result, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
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
                var attribut = await _attributeRepository.GetAttributeByIdAsync(id);
                if (attribut == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                var attributModel = await _attributeRepository.DeleteAttributeAsync(id);

                if (attributModel == false)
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
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateAttributeRequestDto requestDto)
        {
            try
            {
                var attribut = await _attributeRepository.GetAttributeByIdAsync(id);
                if (attribut == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }
                var attributModel = new Models.Attribute
                {
                    SKU = requestDto.SKU,
                    Unit = requestDto.Unit,
                    Size = requestDto.Size,
                    Price = requestDto.Price,
                    StockQuantity = requestDto.StockQuantity

                };
                var result = await _attributeRepository.UpdateAttributeAsync(attributModel);
                if (!result)
                    return CustomResult("Could not save data", HttpStatusCode.BadRequest);

                return CustomResult("Data update successfully", result, HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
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
                var attribut = await _attributeRepository.GetAttributeByIdAsync(id);
                if (attribut == null)
                {
                    return CustomResult("Data not found", HttpStatusCode.NotFound);
                }

                return CustomResult("Data loaded successfully", attribut, HttpStatusCode.OK);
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

