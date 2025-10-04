using AlHamed.Catalog.API.Dependency;
using AlHamed.Catalog.Infrastructure;
using AlHamed.Inventory.API.Dpendencies;
using AlHamed.Inventory.Infrastructure;
using AlHamed.Orders.API.Dependency;
using AlHamed.Orders.Infrastructure;
using AlHamed.SharedKernel.Dependencies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Modules
builder.Services.AddSharedKernelDependancies();
builder.Services.AddOrdersModule(builder.Configuration);
builder.Services.AddInventoryModule(builder.Configuration);
builder.Services.AddCatalogModule (builder.Configuration);

var app = builder.Build();

// Run migrations for each DbContext  of every module
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var ordersDb = services.GetRequiredService<OrdersDbContext>();
    ordersDb.Database.Migrate();

    var inventoryDb = services.GetRequiredService<InventoryDbContext>();
    inventoryDb.Database.Migrate();

    var catalogDb = services.GetRequiredService<CatalogDbContext>();
    catalogDb.Database.Migrate();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
