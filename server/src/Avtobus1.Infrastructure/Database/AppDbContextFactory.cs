using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Avtobus1.Infrastructure.Database;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var basePath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(GetType().Assembly.Location)!, "..", "..", "..", "..", "..", "Avtobus1.Web"));
        if (!Directory.Exists(basePath))
            basePath = Directory.GetCurrentDirectory();
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
        var cs = config.GetConnectionString("Database");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(cs!, new MySqlServerVersion(new Version(11, 0)))
            .Options;
        return new AppDbContext(options);
    }
}
