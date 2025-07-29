using System.Drawing;
using MediaService.Contract.Services.User;
using MediaService.Domain.Abstractions.Repositories;
using MongoDB.Driver;
using Image = MediaService.Domain.ValueObjects.Image;

namespace MediaService.Application.UseCase.V1.Commands.User;

public sealed class ChangeAvatarCommandHandler  : ICommandHandler<ChangeAvatarCommand, Success>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeAvatarCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    } 
    public async Task<Result<Success>> Handle(ChangeAvatarCommand command, CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.FindSingleAsync(user => user.UserId.Id == command.UserId, cancellationToken);
        if (userFound is null)
        {
            throw new Exception("User not found");
        }
        
        var avatar = Image.Of(userFound.FullName + "_avatar", command.Avatar);
        var updateImagesDefinition = Builders<Domain.Models.User>.Update.Set(user => user.Avatar, avatar);
        await _userRepository.UpdateOneAsync(_unitOfWork.ClientSession, userFound.Id, updateImagesDefinition, cancellationToken);
        return Result.Success(new Success("", ""));
    }
}