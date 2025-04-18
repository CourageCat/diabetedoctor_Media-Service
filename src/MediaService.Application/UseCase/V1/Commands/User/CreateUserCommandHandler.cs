using MediaService.Contract.Services.User;
using MediaService.Domain.Abstractions.Repositories;

namespace MediaService.Application.UseCase.V1.Commands.User;
public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Convert request to User Model
        var userCreated = Domain.Models.User.Create(request.Id, request.FullName, request.PublicUrl);
        await _userRepository.CreateAsync(userCreated, cancellationToken);
        return Result.Success(new Success(UserMessage.CreateUserSuccessfully.GetMessage().Code, UserMessage.CreateUserSuccessfully.GetMessage().Message));
    }
}
