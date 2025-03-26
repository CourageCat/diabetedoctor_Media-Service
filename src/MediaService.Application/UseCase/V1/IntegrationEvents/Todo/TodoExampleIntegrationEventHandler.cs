using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events.TodoIntegrationEvents;

namespace MediaService.Application.UseCase.V1.IntegrationEvents.Todo;

public class TodoExampleIntegrationEventHandler : IIntegrationEventHandler<TodoExampleIntegrationEvent>
{
    public async Task Handle(TodoExampleIntegrationEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine(notification.Example);
        await Task.CompletedTask.WaitAsync(cancellationToken);
    }
}