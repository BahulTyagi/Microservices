
using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration config)
    {
        // Register your data access layer services here
        // Example: services.AddScoped<IYourRepository, YourRepository>();

        // services.AddScoped<IUnitOfWork, UnitOfWork>();  

        //string connectionString = config.GetConnectionString("DefaultConnection")!;

        //connectionString = connectionString.Replace("$MYSQL_HOST", Environment.GetEnvironmentVariable("MYSQL_HOST"))
        //                .Replace("$MYSQL_PASSWORD", Environment.GetEnvironmentVariable("MYSQL_PASSWORD"));
        string connectionString = config.GetConnectionString("DefaultConnection")!;

        connectionString = connectionString
            .Replace("$MYSQL_HOST", Environment.GetEnvironmentVariable("MYSQL_HOST"))
            .Replace("$MYSQL_USER", Environment.GetEnvironmentVariable("MYSQL_USER"))
            .Replace("$MYSQL_PASSWORD", Environment.GetEnvironmentVariable("MYSQL_PASSWORD"))
            .Replace("$MYSQL_DATABASE", Environment.GetEnvironmentVariable("MYSQL_DATABASE"));

        services.AddScoped<IProductsRepository, ProductsRepository>();
        services.AddDbContext<ApplicationDbContext>(options =>
         {
             options.UseMySQL(connectionString);

         });
        return services;
    }
}
