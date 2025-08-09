using eCommerce.Infrastructure;
using eCommerce.Core;
using eCommerce.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddInfrastructure();
builder.Services.AddCore();

var app = builder.Build();


app.UseExceptionHandlingMiddleware();

app.UseRouting();
app.UseAuthorization();
app.UseAuthorization();

app.MapControllers();

app.Run();
