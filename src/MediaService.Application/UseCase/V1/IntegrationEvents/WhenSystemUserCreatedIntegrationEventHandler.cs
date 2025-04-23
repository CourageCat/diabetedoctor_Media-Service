using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events;
using MediaService.Contract.Services.Post;
using MediaService.Contract.Services.User;
using MediatR;

namespace MediaService.Application.UseCase.V1.IntegrationEvents;

public class WhenSystemUserCreatedIntegrationEventHandler
    (ISender sender)
    : IIntegrationEventHandler<UserCreatedIntegrationEvent>
{
    public async Task Handle(UserCreatedIntegrationEvent request, CancellationToken cancellationToken)
    {
        await sender.Send(new CreateUserCommand(request.Id, request.FullName, request.ImageUrl), cancellationToken);
    }
}
