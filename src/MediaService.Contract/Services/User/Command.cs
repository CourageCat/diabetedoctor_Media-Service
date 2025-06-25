namespace MediaService.Contract.Services.User;

public record CreateUserCommand(string Id, string FullName, string PublicUrl) : ICommand<Success>;
