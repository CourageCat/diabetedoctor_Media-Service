namespace MediaService.Contract.Services.BookMark;

public record UpdateBookMarkCommand(string PostId, string UserId) : ICommand;
public record RemoveAllPostsFromBookMarkCommand(string UserId) : ICommand;

