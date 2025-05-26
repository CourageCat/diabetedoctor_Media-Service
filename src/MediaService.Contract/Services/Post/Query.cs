using MediaService.Contract.Enumarations.Post;
using static MediaService.Contract.Services.Post.Filter;

namespace MediaService.Contract.Services.Post;
public record GetAllPostsQuery(string? Cursor, int PageSize, PostFilter FilterParams, string SortType, bool IsSortASC) : IQuery<Success<PagedList<PostResponse>>>;
public record GetPostByIdQuery(string Id, string? UserId) : IQuery<Success<PostResponse>>;
public record GetTopViewPostsQuery(string? UserId, int NumberOfPosts, int NumberOfDays) : IQuery<Success<IEnumerable<PostResponse>>>;


