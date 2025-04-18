using MediaService.Infrastructure.EventBus;
using MediaService.Infrastructure.EventBus.Kafka;
using MediaService.Infrastructure.Services;

namespace MediaService.Infrastructure.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructureService(this IHostApplicationBuilder builder)
    {
        builder.AddKafkaSettingEventBus();
        builder.AddKafkaProducer();
        builder.AddKafkaEventPublisher();
        builder.AddKafkaConsumer();
        
        builder.Services.AddSingleton(typeof(IntegrationEventFactory<>));

        builder.Services
          .AddSingleton<ICurrentTimeService, CurrentTimeService>()
          .AddSingleton<IMediaService, MediaService.Infrastructure.Services.MediaService>();
    }
}