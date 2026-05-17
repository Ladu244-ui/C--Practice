using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WebFirstApi.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseMySql(
                "Server=localhost;Database=WeatherDb;User=root;Password=@LUV2code;",
                new MySqlServerVersion(new Version(8, 0, 45))
            );
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}