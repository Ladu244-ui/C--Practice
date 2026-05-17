using System;
using System.Threading.Tasks;
using WebFirstApi.DataLayer;

namespace WebFirstApi.Data
{
    public class WeatherRepository
    {
        private readonly AppDbContext _context;

        public WeatherRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<WeatherForecast> GetAll()
        {
            return _context.WeatherForecasts.ToList();
        }

        public async Task<WeatherForecast> AddAsync(WeatherForecast forecast)
        {
            if (forecast == null) throw new ArgumentNullException(nameof(forecast));

            await _context.WeatherForecasts.AddAsync(forecast);
            var saved = await _context.SaveChangesAsync();
            Console.WriteLine($"WeatherRepository.AddAsync: SaveChanges returned {saved}, id={forecast.Id}");
            return forecast;
        }
    }
}