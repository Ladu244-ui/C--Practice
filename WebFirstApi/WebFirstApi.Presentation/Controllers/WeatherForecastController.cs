using Microsoft.AspNetCore.Mvc;
using WebFirstApi.BusinessLogic;
using WebFirstApi.DataLayer;

namespace WebFirstApi.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly WeatherService _service;

        public WeatherForecastController(WeatherService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] WeatherForecast forecast)
        {
            if (forecast == null)
                return BadRequest("Forecast body is required");

            var saved = await _service.AddAsync(forecast);
            return Ok(saved);
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return _service.GetForecasts();
        }
    }
}