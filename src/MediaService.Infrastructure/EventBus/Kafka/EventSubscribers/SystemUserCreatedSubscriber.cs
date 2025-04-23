using MediaService.Contract.Common.Constant;
using MediaService.Contract.Common.Constant.Event;
using MediaService.Contract.EventBus.Events;
namespace MediaService.Infrastructure.EventBus.Kafka.EventSubscribers;
public class SystemUserCreatedSubscriber(
    ILogger<KafkaSubscriberBase> logger,
    IOptions<KafkaSetting> kafkaSetting,
    IntegrationEventFactory integrationEventFactory,
    IServiceScopeFactory serviceScopeFactory
)
    : KafkaSubscriberBase(logger, kafkaSetting, MediaConstant.UserTopic, MediaConstant.UserGroup)
{
    protected override async Task ProcessMessageAsync(EventEnvelope messageValue, CancellationToken stoppingToken)
    {
        try
        {
            var @event = integrationEventFactory.CreateEvent(messageValue.EventTypeName, messageValue.Message);
            if (@event is not null)
            {
                using var scope = serviceScopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.Publish(@event, stoppingToken);
                await Task.CompletedTask;
            }
            else
            {
                logger.LogWarning("Event type not found: {t}", messageValue.EventTypeName);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while processing the message.");
        }
    }
}