using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace ProductsMicroservice.API.ApiEndpoints;

public static class ProductApiEndpoints
{
    public static IEndpointRouteBuilder MapPProductApiEndpoints(this IEndpointRouteBuilder app)
    {

        app.MapGet("/api/products", async (IProductsService productsService) =>
        {
           List<ProductResponse?> products= await  productsService.GetAllProducts();
            return Results.Ok(products);
        });

        app.MapGet("/api/products/search/productid/{id}", async (IProductsService productsService, Guid id) => 
        {
            ProductResponse? product= await productsService.GetProductByCondition(temp=> temp.ProductID==id);
            if (product == null)
            {
                return Results.NotFound($"Product with ID {id} not found.");
            }
            return Results.Ok(product);
        });

        return app;
    }
}
