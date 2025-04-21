using MediaService.Contract.Services.Post;
using Microsoft.Extensions.Logging;

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class NotiPostCreatedCommandHandler : ICommandHandler<NotiPostCreatedCommand>
{
    private readonly ILogger<NotiPostCreatedCommandHandler> _logger;

    public NotiPostCreatedCommandHandler(ILogger<NotiPostCreatedCommandHandler> logger)
    {
        _logger = logger;
    }

    public Task<Result> Handle(NotiPostCreatedCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Information [{info}]...", request);
        return null;
    }
}
