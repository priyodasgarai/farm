using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;

namespace Farm.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {

        [HttpPost("clear-cookie")]
        public IActionResult ClearMyCookie()
        {
            Response.Cookies.Append("MyCookieName", "", new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(-1), // Set expiration to a past date
                HttpOnly = true, // Optional, depending on your cookie's original settings
                Secure = true, // Optional, depending on your cookie's original settings
                SameSite = SameSiteMode.Lax // Optional, depending on your cookie's original settings
            });
            return Ok("Cookie cleared.");
        }








        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public  WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        //[HttpGet(Name = "GetBrand")]
        //public async Task<IActionResult> GetPaginateBrands(int id)
        //{
        //   return Ok(id);
        //}
        [HttpGet]
        [Route("GetPaginateProducts")]
        public async Task<IActionResult> GetPaginateBrands(int id)
        {
            return Ok(id);
        }
    }
}
