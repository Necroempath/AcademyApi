using SimpleInjector;
using System.Configuration;
using System.Data;
using System.Windows;
using AcademyApi.Configurations;
using AcademyApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AcademyApi;

public partial class App : Application
{
    public static Container Container = new();
 
    protected override void OnStartup(StartupEventArgs e)
    {
        Register();
    }
    

    private void Register()
    {
        Container.RegisterSingleton<AppDbContext>(() =>
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(ConfigurationLoader.LoadConfiguration()
                .GetConnectionString("Default")).Options;
            
            return new AppDbContext(options);
        });
    }
}