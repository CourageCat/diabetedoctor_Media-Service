using MediaService.Application.DependencyInjection.Extensions;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Infrastructure.Services;
using MediaService.Persistence;
using MediaService.Persistence.SeedData;

var builder = WebApplication.CreateBuilder(args);

builder.AddWebService();
builder.AddInfrastructureService();
builder.AddApplicationService();
builder.AddPersistenceServices();

var app = builder.Build();
// Seed Data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    var seeder = new SeedData(context, new NormalizeService());
    await seeder.SeedAsync(); // Use instance method
}
app.ConfigureMiddleware();
app.Run();