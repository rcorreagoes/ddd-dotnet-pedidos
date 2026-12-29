using Store.Api;
using Store.Application.Orders;
using Store.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Store") ?? "Data Source=store.db");
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<OrderUseCases>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BusinessExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapOrders();

await app.Services.CreateDatabaseAsync();
app.Run();

public partial class Program;
