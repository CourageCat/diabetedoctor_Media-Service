using MediaService.Application.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddWebService();
builder.AddInfrastructureService();
builder.AddApplicationService();
builder.AddPersistenceServices();

var app = builder.Build();
app.ConfigureMiddleware();
app.Run();