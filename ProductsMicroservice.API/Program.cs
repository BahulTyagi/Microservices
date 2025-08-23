using BusinessLogicLayer;
using DataAccessLayer;
using FluentValidation.AspNetCore;
using ProductsMicroservice.API.ApiEndpoints;
using ProductsMicroservice.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataAccessLayer(builder.Configuration);
builder.Services.AddBusinessLogicLayer();
builder.Services.AddControllers();

//fluentvalidation
builder.Services.AddFluentValidationAutoValidation();
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.UseExceptionHandlingMiddleware(); // Use the custom exception handling middleware

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapPProductApiEndpoints();
app.Run();
