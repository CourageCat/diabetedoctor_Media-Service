using MediaService.Contract.Services.User;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.User;
public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Success>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var id = ObjectId.GenerateNewId();
        var userCreated = Domain.Models.User.Create(id, request.FullName, Image.Of("", request.PublicUrl), UserId.Of(request.Id));
        await _unitOfWork.StartTransactionAsync(cancellationToken);
        try
        {
            await _userRepository.CreateAsync(_unitOfWork.ClientSession, userCreated, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return Result.Success(new Success(UserMessage.CreateUserSuccessfully.GetMessage().Code, UserMessage.CreateUserSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            throw;
        }
    }
}
