using System.Collections.Generic;
using System.Threading.Tasks;
using WebFirstApi.Data;
using WebFirstApi.DataLayer;

namespace WebFirstApi.BusinessLogic
{
    public class WeatherService
    {
        private readonly WeatherRepository _repository;

        public WeatherService(WeatherRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<WeatherForecast> GetForecasts()
        {
            return _repository.GetAll();
        }

        public async Task<WeatherForecast> AddAsync(WeatherForecast forecast)
        {
            return await _repository.AddAsync(forecast);
        }
    }
}
