using BusinessLogicLayer.Mappers;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        // Register your data access layer services here
        // Example: services.AddScoped<IYourRepository, YourRepository>();
        services.AddValidatorsFromAssembly(typeof(ProductsService).Assembly);
        services.AddScoped<IProductsService, ProductsService>();
        services.AddAutoMapper(typeof(ProductAddRequestToProductMappingProfile).Assembly);
       
        return services;
    }
}
