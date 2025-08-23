using eCommerce.Infrastructure;
using eCommerce.Core;
using eCommerce.API.Middlewares;
using eCommerce.Core.Mapper;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddInfrastructure();
builder.Services.AddCore();
builder.Services.AddAutoMapper(typeof(ApplicationUserMapper).Assembly);


builder.Services.AddFluentValidationAutoValidation();
var app = builder.Build();


app.UseExceptionHandlingMiddleware();

app.UseRouting();
app.UseAuthorization();
app.UseAuthorization();

app.MapControllers();

app.Run();
