using ConsoleApp.Database;
using ConsoleApp.Services;
using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QueryLib;
using System;

namespace ConsoleApp;

internal class Program
{
    static void Main(string[] args)
    {
        using IHost host = CreateHostBuilder(args).Build();

        var app = host.Services.GetRequiredService<App>();

        using IServiceScope scope = host.Services.CreateScope();
        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        db.Database.EnsureCreated();

        app.RunAsync(args).Wait();
    }

    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

                string connectionString = config.GetConnectionString("DefaultConnection")!;

                services.AddDbContext<ApplicationDbContext>(opt =>
                {
                    opt.UseNpgsql(connectionString);
                });

                services.AddQueryLib(context.Configuration);

                services.AddScoped<IQueryLibService, QueryLibService>();

                services.AddSingleton<App>();
            });
}
