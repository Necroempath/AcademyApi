using AcademyApi.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AcademyApi.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>();
            options.UseSqlServer(ConfigurationLoader.LoadConfiguration().GetConnectionString("Default"));
        
        return new AppDbContext(options.Options);
    }
}
