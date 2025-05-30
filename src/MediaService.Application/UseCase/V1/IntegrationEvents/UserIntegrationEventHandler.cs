using DnsClient.Internal;
using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events.UserIntegrationEvents;
using MediaService.Contract.Services.User;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MediaService.Application.UseCase.V1.IntegrationEvents;

public class UserIntegrationEventHandler
    (ISender sender, ILogger<UserCreatedIntegrationEvent> logger)
    : IIntegrationEventHandler<UserCreatedIntegrationEvent>
{
    public async Task Handle(UserCreatedIntegrationEvent request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Id)){
            logger.LogWarning("Skipping because User Id is missing!");
            return;
        }
        await sender.Send(new CreateUserCommand(request.Id, request.FullName, request.Avatar), cancellationToken);
    }
}
