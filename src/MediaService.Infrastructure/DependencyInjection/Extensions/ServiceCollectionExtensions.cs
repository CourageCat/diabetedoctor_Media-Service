using MediaService.Contract.Infrastructure.Services;

namespace MediaService.Infrastructure.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructureService(this IHostApplicationBuilder builder)
    {
        builder.AddKafkaSettingEventBus();
        builder.AddKafkaProducer();
        builder.AddKafkaEventPublisher();
        builder.AddKafkaConsumer();
        
        builder.Services.AddSingleton(typeof(IntegrationEventFactory));

        builder.Services
          .AddSingleton<ICurrentTimeService, CurrentTimeService>()
          .AddSingleton<INormalizeService, NormalizeService>()
          .AddSingleton<IMediaService, Services.MediaService>()
          .AddSingleton(typeof(ISearchEngineService<>), typeof(SearchEngineService<>))
          .AddScoped<IUserContext, UserContext>();
    }
}