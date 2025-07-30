using DnsClient.Internal;
using MediaService.Contract.Enumarations.User;
using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events.UserIntegrationEvents;
using MediaService.Contract.Services.User;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MediaService.Application.UseCase.V1.IntegrationEvents;

public class UserIntegrationEventHandler
    (ISender sender, ILogger<UserInfoCreatedProfileIntegrationEvent> logger)
    : IIntegrationEventHandler<UserInfoCreatedProfileIntegrationEvent>, IIntegrationEventHandler<UserInfoUpdatedProfileIntegrationEvent>
{
    public async Task Handle(UserInfoCreatedProfileIntegrationEvent @event, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(@event.UserId)){
            logger.LogWarning("Skipping because User Id is missing!");
            return;
        }

        if (@event.Role == (int)RoleType.Doctor)
        {
            var fullName = string.Join(" ",
                new[] { @event.FullName.FirstName, @event.FullName.MiddleName, @event.FullName.LastName }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));
            await sender.Send(new CreateUserCommand(@event.UserId, fullName, @event.Avatar), cancellationToken);
        }
    }

    public async Task Handle(UserInfoUpdatedProfileIntegrationEvent notification, CancellationToken cancellationToken)
    {
        var fullName = notification.FullName is not null ? string.Join(" ",
            new[] { notification.FullName.FirstName, notification.FullName.MiddleName, notification.FullName.LastName }
                .Where(x => !string.IsNullOrWhiteSpace(x))) : null;
        await sender.Send(new UpdateUserCommand(notification.UserId, fullName, notification.Avatar), cancellationToken);
    }
}
