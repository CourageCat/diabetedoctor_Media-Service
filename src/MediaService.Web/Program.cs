using Elastic.Clients.Elasticsearch.TransformManagement;
using MediaService.Application.DependencyInjection.Extensions;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Domain.Abstractions;
using MediaService.Infrastructure.Services;
using MediaService.Persistence.SeedData;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.AddWebService();
builder.AddInfrastructureService();
builder.AddApplicationService();
builder.AddPersistenceServices();

var app = builder.Build();
// Seed Data
using (var scope = app.Services.CreateScope())
{

    var context = scope.ServiceProvider.GetRequiredService<IMongoDbContext>();
    var settings = new ElasticSearchSetting
    {
        Url = builder.Configuration["ElasticSearchSetting:Url"],
        DefaultIndex = builder.Configuration["ElasticSearchSetting:DefaultIndex"]
    };
    IOptions<ElasticSearchSetting> options = Options.Create(settings);

    var cancellationToken = new CancellationToken();
    var seeder = new SeedData(context, new NormalizeService(), new SearchEngineService<PostSearchDTO>(options), cancellationToken);
    await seeder.SeedAsync(); // Use instance method
}
app.ConfigureMiddleware();
app.Run();