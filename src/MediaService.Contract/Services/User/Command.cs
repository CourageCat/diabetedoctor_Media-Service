using MediaService.Contract.DTOs.UserDTOs;

namespace MediaService.Contract.Services.User;

public record CreateUserCommand(string Id, string FullName, string PublicUrl) : ICommand<Success>;
public record UpdateUserCommand(string UserId, string? FullName, string? Avatar) :  ICommand<Success>;
