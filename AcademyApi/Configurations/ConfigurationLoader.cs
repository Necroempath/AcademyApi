using Microsoft.Extensions.Configuration;

namespace AcademyApi.Configurations;

public static class ConfigurationLoader
{
    public static IConfiguration LoadConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json").Build();
    }
}