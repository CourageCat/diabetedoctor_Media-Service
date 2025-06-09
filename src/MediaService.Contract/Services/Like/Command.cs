namespace MediaService.Contract.Services.Like;

public record LikePostCommand(string UserId, string PostId) : ICommand;

