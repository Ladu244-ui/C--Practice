using System;
using System.Linq;
using WebFirstApi.Data;
using WebFirstApi.BusinessLogic;
using WebFirstApi.DataLayer;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 45))
    ));

// Register your services here
builder.Services.AddScoped<WeatherRepository>();
builder.Services.AddScoped<WeatherService>();

var app = builder.Build();

// Development-time seeding: ensure database exists and add sample data automatically
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        // Ensure database and tables are created (useful when migrations are not applied)
        db.Database.EnsureCreated();

        if (!db.WeatherForecasts.Any())
        {
            var seed = new[]
            {
                new WeatherForecast { Date = DateOnly.FromDateTime(DateTime.UtcNow), TemperatureC = 20, Summary = "Sunny" },
                new WeatherForecast { Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), TemperatureC = 18, Summary = "Cloudy" }
            };

            db.WeatherForecasts.AddRange(seed);
            var saved = db.SaveChanges();
            Console.WriteLine($"Database seeded with {saved} WeatherForecast records.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Seeding failed: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();