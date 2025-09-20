using CoreApiResponse;
using Farm.Interfaces;
using Farm.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Farm.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : BaseController
    {
        private readonly ILogger<MasterController> _logger;
        private readonly IFileService _fileService;
        private readonly IBrandRepository _brandRepository;
        public MasterController(ILogger<MasterController> logger, IFileService fileService, IBrandRepository brandRepository)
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
    }
}
