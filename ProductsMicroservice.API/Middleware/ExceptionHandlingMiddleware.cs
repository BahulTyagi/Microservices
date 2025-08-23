
using Microsoft.AspNetCore.Mvc;

namespace ProductsMicroservice.API.Middleware;

// You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public Task Invoke(HttpContext httpContext)
    {
        try { 
             return _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred while processing the request."+ ex.Message);
            httpContext.Response.StatusCode = 500; // Internal Server Error
            httpContext.Response.ContentType = "application/json";
            return httpContext.Response.WriteAsync(new
            {
                StatusCode = 500,
                Message = "An unexpected error occurred. Please try again later."
            }.ToString());
        }
    }
}

// Extension method used to add the middleware to the HTTP request pipeline.
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
