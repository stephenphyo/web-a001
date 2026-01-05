using Catalog.Application.Interfaces;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.Persistence;
using Catalog.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Catalog.Infrastructure.DI;

public static class ServiceCollection
{
    public static IServiceCollection AddCatalogInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment
        )
    {
        services.AddDbContext<CatalogDbContext>(options =>
        {
            // if (environment.IsProduction())
            // {
            //     var server = Environment.GetEnvironmentVariable("MSSQL_DATABASE_SERVER");
            //     var port = Environment.GetEnvironmentVariable("MSSQL_DATABASE_PORT");
            //     var database = Environment.GetEnvironmentVariable("MSSQL_DATABASE_DATABASE");
            //     var username = Environment.GetEnvironmentVariable("MSSQL_DATABASE_USERNAME");
            //     var password = Environment.GetEnvironmentVariable("MSSQL_DATABASE_PASSWORD");

            //     options.UseLazyLoadingProxies().UseSqlServer(
            //         $"Server={server},{port};Database={database};User ID={username};Password={password};Trusted_Connection=False;TrustServerCertificate=True"
            //     );
            // }
            // if (environment.IsDevelopment())
            // {
            //     options.UseLazyLoadingProxies().UseInMemoryDatabase("InMem");
            // }
            options.UseSqlServer(configuration.GetConnectionString("CatalogDB"));
        });

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
