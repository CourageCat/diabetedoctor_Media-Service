namespace MediaService.Contract.Services.User;

public record CreateUserCommand(string Id, string FullName, string PublicUrl) : ICommand<Success>;
public record ChangeAvatarCommand(string UserId, string Avatar) :  ICommand<Success>;
