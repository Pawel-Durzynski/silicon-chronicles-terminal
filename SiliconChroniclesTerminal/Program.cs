using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Extensions.Logging;
using SiliconChronicles.BusinessLogic;
using SiliconChronicles.Core.Configurations;

internal class Program
{
    public static async Task<int> Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        LogManager.Configuration = new NLogLoggingConfiguration(config.GetSection("NLog"));

        var builder = Host.CreateDefaultBuilder(args)
            .UseServiceProviderFactory(new AutofacServiceProviderFactory())
            .ConfigureAppConfiguration((hostContext, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddNLog(config);
            })
            .ConfigureContainer<ContainerBuilder>(cb =>
            {
                cb.RegisterModule<DefaultModule>();
                cb.RegisterModule<SiliconChronicles.BusinessLogic.Configurations.DefaultModule>();
                cb.RegisterModule<SiliconChronicles.BusinessLogic.Configurations.AutoMapperModule>();
            });

        var host = builder.Build();

        try
        {
            using var scope = host.Services.CreateScope();
            var serviceProvider = scope.ServiceProvider;

            // Access registered services
            var serviceManager = serviceProvider.GetRequiredService<IServiceManager>();
            var mapper = serviceProvider.GetRequiredService<IMapper>();
            var appSettings = serviceProvider.GetRequiredService<AppSettings>();
            var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

            logger.LogInformation("Application started");
            logger.LogInformation("Default Culture: {Culture}", appSettings.DefaultCulture);

            await serviceManager.StartService.Start();

            logger.LogInformation("Application completed successfully");

            Console.ReadLine();
            return 0;
        }
        catch (Exception ex)
        {
            var logger = LogManager.GetCurrentClassLogger();
            logger.Error(ex, "Application failed with critical error");

            Console.WriteLine($"Application failed: {ex.Message}");
            Console.ReadLine();
            return 1;
        }
        finally
        {
            LogManager.Shutdown();
        }
    }
}