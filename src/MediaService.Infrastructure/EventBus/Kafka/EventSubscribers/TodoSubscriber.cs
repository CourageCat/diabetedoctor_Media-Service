using MediaService.Contract.EventBus.Events.TodoIntegrationEvents;
using MediaService.Infrastructure.EventBus;

namespace MediaService.Infrastructure.EventBus.Kafka.EventSubscribers;

public class TodoSubscriber(
    ILogger<KafkaSubscriberBase> logger,
    IOptions<KafkaSetting> kafkaSetting,
    IntegrationEventFactory integrationEventFactory,
    IServiceScopeFactory serviceScopeFactory
)
    : KafkaSubscriberBase(logger, kafkaSetting, "chat_topic", "todo_group")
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
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}