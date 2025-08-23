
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
        services.AddScoped<IProductsRepository, ProductsRepository>();
        services.AddDbContext<ApplicationDbContext>(options =>
         {
             options.UseMySQL(config.GetConnectionString("DefaultConnection")!);

         });
        return services;
    }
}
