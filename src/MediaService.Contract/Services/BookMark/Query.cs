namespace MediaService.Contract.Services.BookMark;
public record GetAllPostsFromBookMarkQuery(string UserId) : IQuery<Success<IEnumerable<BookMarkResponse>>>;