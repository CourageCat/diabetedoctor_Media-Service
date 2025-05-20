using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events;
using MediaService.Contract.Services.User;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MediaService.Application.UseCase.V1.IntegrationEvents;

public class UserIntegrationEventHandler
    (ISender sender, ILogger<UserIntegrationEventHandler> logger)
    : IIntegrationEventHandler<UserCreatedIntegrationEvent>
{
    public async Task Handle(UserCreatedIntegrationEvent request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Subcribing event {nameof(UserCreatedIntegrationEvent)}");
        await sender.Send(new CreateUserCommand(request.Id, request.FullName, request.Avatar), cancellationToken);
    }
}
